
namespace HairiMobilesApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        // Main product image
        public string Image { get; set; } = string.Empty;

        // Multiple product images for swipe gallery
        public List<string> Images { get; set; } = new();

        public int Stock { get; set; }

        // Product highlights
        public List<string> Highlights { get; set; } = new();

        // Complete product specifications
        public List<ProductSpecification> Specifications { get; set; } = new();

        // Additional product information
        public string Warranty { get; set; } = "Contact seller for warranty details";

        public string ManufacturerInfo { get; set; } = string.Empty;

        public string InTheBox { get; set; } = string.Empty;

        // Seller information
        public string SellerName { get; set; } = "Hairi Mobile Repairing Center";

        // Delivery information
        public string DeliveryEstimate { get; set; } = string.Empty;
    }

    public class ProductSpecification
    {
        public string Category { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;
    }
}
