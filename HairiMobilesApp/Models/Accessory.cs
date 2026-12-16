
namespace HairiMobilesApp.Models
{
    public class Accessory
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new();

        public int Stock { get; set; }

        public List<string> Highlights { get; set; } = new();

        public List<ProductSpecification> Specifications { get; set; } = new();

        public string Warranty { get; set; } =
            "Contact seller for warranty details";

        public string ManufacturerInfo { get; set; } =
            string.Empty;

        public string InTheBox { get; set; } =
            string.Empty;

        public string SellerName { get; set; } =
            "Hairi Mobile Repairing Center";

        public string DeliveryEstimate { get; set; } =
            "Delivery estimate will be confirmed by the seller.";
    }
}
