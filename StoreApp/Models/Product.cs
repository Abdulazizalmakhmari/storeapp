using Microsoft.EntityFrameworkCore;

using Azure;

namespace StoreApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        [Precision(18, 3)]
        public decimal Price { get; set; }


        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        
        public ProductDetail? Detail { get; set; }


        public List<Tag> Tags { get; set; } = new();
    }
}