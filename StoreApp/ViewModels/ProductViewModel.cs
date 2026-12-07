using System.ComponentModel.DataAnnotations;

namespace StoreApp.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Range(0, 999999999)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public string? Description { get; set; }

        public string? Warranty { get; set; }

        public List<int> TagIds { get; set; } = new();
    }
}