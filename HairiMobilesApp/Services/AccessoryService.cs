
using HairiMobilesApp.Models;

namespace HairiMobilesApp.Services
{
    public class AccessoryService
    {
        public List<Accessory> GetAccessories()
        {
            return new List<Accessory>
            {
                new Accessory
                {
                    Id = 1,
                    Name = "Fast Charger 25W",
                    Category = "Charger",
                    Price = 499,
                    Description = "25W Fast Charging Adapter",
                    Image = "fast_charger_25w.jpg",
                    Images = new List<string>
                    {
                        "fast_charger_25w.jpg",
                        "fast_charger_25w_back.jpg",
                        "fast_charger_25w_side.jpg"
                    },
                    Stock = 20,

                    Highlights = new List<string>
                    {
                        "25W charging support (demo)",
                        "Compact charger design",
                        "Suitable devices to be verified",
                        "Charging cable availability depends on package"
                    },

                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Product Type", Value = "Wall Charger" },
                        new() { Category = "General", Name = "Power Output", Value = "25W (demo listing)" },
                        new() { Category = "Connectivity", Name = "Connector", Value = "To be verified" },
                        new() { Category = "Compatibility", Name = "Compatible Devices", Value = "To be confirmed" }
                    },

                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Manufacturer and country of origin: Refer to product packaging.",
                    InTheBox = "Charging adapter\nCable availability to be confirmed.",
                    SellerName = "Hairi Mobile Repairing Center"
                },

                new Accessory
                {
                    Id = 2,
                    Name = "USB Type-C Cable",
                    Category = "Cable",
                    Price = 199,
                    Description = "Fast Charging Type-C Cable",
                    Image = "usb_type_c_cable.jpg",
                    Images = new List<string>
                    {
                        "usb_type_c_cable.jpg",
                        "usb_type_c_cable_back.jpg",
                        "usb_type_c_cable_side.jpg"
                    },
                    Stock = 30,

                    Highlights = new List<string>
                    {
                        "USB Type-C connector",
                        "Charging and data transfer support to be verified",
                        "Everyday use cable",
                        "Cable length to be confirmed"
                    },

                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Product Type", Value = "USB Cable" },
                        new() { Category = "Connectivity", Name = "Connector Type", Value = "USB Type-C" },
                        new() { Category = "Performance", Name = "Charging Speed", Value = "To be verified" },
                        new() { Category = "Physical Details", Name = "Cable Length", Value = "To be confirmed" }
                    },

                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Manufacturer details: Refer to product packaging.",
                    InTheBox = "1 x USB Type-C Cable",
                    SellerName = "Hairi Mobile Repairing Center"
                },

                new Accessory
                {
                    Id = 3,
                    Name = "Bluetooth Earbuds",
                    Category = "Earphones",
                    Price = 999,
                    Description = "Wireless Bluetooth Earbuds",
                    Image = "bluetooth_earbuds.jpg",
                    Images = new List<string>
                    {
                        "bluetooth_earbuds.jpg",
                        "bluetooth_earbuds_back.jpg",
                        "bluetooth_earbuds_side.jpg"
                    },
                    Stock = 12,

                    Highlights = new List<string>
                    {
                        "Wireless audio experience",
                        "Bluetooth connectivity",
                        "Charging case included (demo)",
                        "Battery backup to be verified"
                    },

                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Product Type", Value = "Wireless Earbuds" },
                        new() { Category = "Connectivity", Name = "Connection", Value = "Bluetooth" },
                        new() { Category = "Battery", Name = "Playback Time", Value = "To be verified" },
                        new() { Category = "Battery", Name = "Charging Type", Value = "To be confirmed" }
                    },

                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Brand and manufacturer details: Refer to product packaging.",
                    InTheBox = "Earbuds\nCharging case\nCharging cable (to be confirmed)\nUser documentation",
                    SellerName = "Hairi Mobile Repairing Center"
                },

                new Accessory
                {
                    Id = 4,
                    Name = "Mobile Back Cover",
                    Category = "Cover",
                    Price = 149,
                    Description = "Premium Mobile Back Cover",
                    Image = "mobile_back_cover.jpg",
                    Images = new List<string>
                    {
                        "mobile_back_cover.jpg",
                        "mobile_back_cover_back.jpg",
                        "mobile_back_cover_side.jpg"
                    },
                    Stock = 25,

                    Highlights = new List<string>
                    {
                        "Protective back cover",
                        "Lightweight design",
                        "Camera cutout design",
                        "Compatible mobile model must be confirmed"
                    },

                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Product Type", Value = "Mobile Back Cover" },
                        new() { Category = "Material", Name = "Material", Value = "To be confirmed" },
                        new() { Category = "Compatibility", Name = "Compatible Model", Value = "Select mobile model before purchase" },
                        new() { Category = "Design", Name = "Colour", Value = "To be confirmed" }
                    },

                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Manufacturer details: Refer to product packaging.",
                    InTheBox = "1 x Mobile Back Cover",
                    SellerName = "Hairi Mobile Repairing Center"
                },

                new Accessory
                {
                    Id = 5,
                    Name = "Tempered Glass",
                    Category = "Screen Protection",
                    Price = 99,
                    Description = "Screen Protection Glass",
                    Image = "tempered_glass.jpg",
                    Images = new List<string>
                    {
                        "tempered_glass.jpg",
                        "tempered_glass_back.jpg",
                        "tempered_glass_side.jpg"
                    },
                    Stock = 40,

                    Highlights = new List<string>
                    {
                        "Screen protection accessory",
                        "Touchscreen compatibility to be verified",
                        "Scratch protection (depending on product)",
                        "Compatible mobile model must be confirmed"
                    },

                    Specifications = new List<ProductSpecification>
                    {
                        new() { Category = "General", Name = "Product Type", Value = "Tempered Glass" },
                        new() { Category = "Compatibility", Name = "Compatible Model", Value = "Select mobile model before purchase" },
                        new() { Category = "Design", Name = "Coverage", Value = "To be confirmed" },
                        new() { Category = "Material", Name = "Glass Type", Value = "To be verified" }
                    },

                    Warranty = "Demo: Warranty details to be confirmed with seller.",
                    ManufacturerInfo = "Manufacturer details: Refer to product packaging.",
                    InTheBox = "1 x Tempered Glass\nInstallation accessories depend on package.",
                    SellerName = "Hairi Mobile Repairing Center"
                }
            };
        }
    }
}
