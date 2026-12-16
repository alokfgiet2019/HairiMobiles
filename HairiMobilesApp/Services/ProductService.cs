
using HairiMobilesApp.Models;

namespace HairiMobilesApp.Services
{
    public class ProductService
    {
        public List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Samsung Galaxy A15",
                    Brand = "Samsung",
                    Price = 15999,
                    Description = "Demo description: Samsung smartphone with a large display, multi-camera setup and long-lasting battery.",
                    Image = "samsung_galaxy_a15.jpg",
                    Images = new List<string>
                    {
                        "samsung_galaxy_a15.jpg",
                        "samsung_galaxy_a15_back.jpg",
                        "samsung_galaxy_a15_side.jpg"
                    },
                    Stock = 10,
                    SellerName = "Hairi Mobile Repairing Center",
                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Brand: Samsung\nCountry of origin: Check product packaging.\nManufacturer details: Refer to product box.",
                    InTheBox = "Handset\nUSB cable\nSIM ejector tool\nDocumentation\nOther accessories depend on actual package.",
                    Highlights = new List<string>
                    {
                        "Large display (demo information)",
                        "Multi-camera setup (demo information)",
                        "Long-lasting battery (demo information)",
                        "Android smartphone"
                    },
                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Brand", Value = "Samsung" },
                        new() { Category = "General", Name = "Model", Value = "Galaxy A15" },
                        new() { Category = "General", Name = "Browse Type", Value = "Smartphone" },
                        new() { Category = "Display Features", Name = "Display", Value = "Large touchscreen (demo)" },
                        new() { Category = "Camera Features", Name = "Rear Camera", Value = "Multi-camera setup (demo)" },
                        new() { Category = "Battery & Power", Name = "Battery", Value = "Capacity to be verified" },
                        new() { Category = "Memory & Storage", Name = "RAM", Value = "Variant to be verified" },
                        new() { Category = "Memory & Storage", Name = "Internal Storage", Value = "Variant to be verified" },
                        new() { Category = "Connectivity", Name = "Network Type", Value = "Check actual variant" }
                    }
                },

                new Product
                {
                    Id = 2,
                    Name = "Redmi Note 14",
                    Brand = "Redmi",
                    Price = 17999,
                    Description = "Demo description: Redmi smartphone with a modern display, camera features and everyday performance.",
                    Image = "redmi_note_14.jpg",
                    Images = new List<string>
                    {
                        "redmi_note_14.jpg",
                        "redmi_note_14_back.jpg",
                        "redmi_note_14_side.jpg"
                    },
                    Stock = 8,
                    SellerName = "Hairi Mobile Repairing Center",
                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Brand: Redmi\nCountry of origin: Check product packaging.\nManufacturer details: Refer to product box.",
                    InTheBox = "Handset\nUSB cable\nSIM ejector tool\nDocumentation\nOther accessories depend on actual package.",
                    Highlights = new List<string>
                    {
                        "Modern display (demo information)",
                        "Camera features (demo information)",
                        "Everyday smartphone performance",
                        "Android smartphone"
                    },
                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Brand", Value = "Redmi" },
                        new() { Category = "General", Name = "Model", Value = "Note 14" },
                        new() { Category = "General", Name = "Browse Type", Value = "Smartphone" },
                        new() { Category = "Display Features", Name = "Display", Value = "To be verified" },
                        new() { Category = "Camera Features", Name = "Rear Camera", Value = "To be verified" },
                        new() { Category = "Battery & Power", Name = "Battery", Value = "Capacity to be verified" },
                        new() { Category = "Memory & Storage", Name = "RAM", Value = "Variant to be verified" },
                        new() { Category = "Memory & Storage", Name = "Internal Storage", Value = "Variant to be verified" },
                        new() { Category = "Connectivity", Name = "Network Type", Value = "Check actual variant" }
                    }
                },

                new Product
                {
                    Id = 3,
                    Name = "Realme Narzo",
                    Brand = "Realme",
                    Price = 12999,
                    Description = "Demo description: Realme smartphone designed for everyday communication and entertainment.",
                    Image = "realme_narzo.jpg",
                    Images = new List<string>
                    {
                        "realme_narzo.jpg",
                        "realme_narzo_back.jpg",
                        "realme_narzo_side.jpg"
                    },
                    Stock = 5,
                    SellerName = "Hairi Mobile Repairing Center",
                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Brand: Realme\nCountry of origin: Check product packaging.\nManufacturer details: Refer to product box.",
                    InTheBox = "Handset\nUSB cable\nSIM ejector tool\nDocumentation\nOther accessories depend on actual package.",
                    Highlights = new List<string>
                    {
                        "Everyday smartphone (demo information)",
                        "Touchscreen display",
                        "Camera features to be verified",
                        "Android smartphone"
                    },
                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Brand", Value = "Realme" },
                        new() { Category = "General", Name = "Model", Value = "Narzo" },
                        new() { Category = "General", Name = "Browse Type", Value = "Smartphone" },
                        new() { Category = "Display Features", Name = "Display", Value = "To be verified" },
                        new() { Category = "Camera Features", Name = "Rear Camera", Value = "To be verified" },
                        new() { Category = "Battery & Power", Name = "Battery", Value = "Capacity to be verified" },
                        new() { Category = "Memory & Storage", Name = "RAM", Value = "Variant to be verified" },
                        new() { Category = "Memory & Storage", Name = "Internal Storage", Value = "Variant to be verified" },
                        new() { Category = "Connectivity", Name = "Network Type", Value = "Check actual variant" }
                    }
                }
            };
        }
    }
}
