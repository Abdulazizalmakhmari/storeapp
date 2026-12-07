using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreApp.Data;
using StoreApp.Models;
using StoreApp.ViewModels;

namespace StoreApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .ToListAsync();

            return View(products);
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // CREATE GET
        public async Task<IActionResult> Create()
        {
            await LoadLists();

            return View(new ProductViewModel());
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProductViewModel model)
        {
            await ValidateRelations(model);

            if (!ModelState.IsValid)
            {
                await LoadLists();
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                CategoryId = model.CategoryId,

                Detail = new ProductDetail
                {
                    Description = model.Description ?? "",
                    Warranty = model.Warranty ?? ""
                },

                Tags = await _context.Tags
                    .Where(t => model.TagIds.Contains(t.Id))
                    .ToListAsync()
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Description = product.Detail?.Description,
                Warranty = product.Detail?.Warranty,

                TagIds = product.Tags
                    .Select(t => t.Id)
                    .ToList()
            };

            await LoadLists();

            return View(model);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, ProductViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            await ValidateRelations(model);

            if (!ModelState.IsValid)
            {
                await LoadLists();
                return View(model);
            }

            var product = await _context.Products
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;

            if (product.Detail == null)
            {
                product.Detail = new ProductDetail();
            }

            product.Detail.Description =
                model.Description ?? "";

            product.Detail.Warranty =
                model.Warranty ?? "";

            product.Tags = await _context.Tags
                .Where(t => model.TagIds.Contains(t.Id))
                .ToListAsync();

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load Categories and Tags
        private async Task LoadLists()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name");

            ViewBag.Tags = await _context.Tags.ToListAsync();
        }

        // Validate Relationships
        private async Task ValidateRelations(
            ProductViewModel model)
        {
            if (!await _context.Categories.AnyAsync(
                c => c.Id == model.CategoryId))
            {
                ModelState.AddModelError(
                    nameof(model.CategoryId),
                    "Select a valid category.");
            }

            var count = await _context.Tags
                .CountAsync(t => model.TagIds.Contains(t.Id));

            if (count != model.TagIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    nameof(model.TagIds),
                    "Invalid tags.");
            }
        }
    }
}