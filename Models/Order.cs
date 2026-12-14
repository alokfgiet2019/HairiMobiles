using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string Address { get; set; } = "";

        public List<CartItem> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Order Placed";

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string StatusMessage
        {
            get
            {
                return Status switch
                {
                    "Order Placed" => "Your order has been received.",
                    "Processing" => "Your order is being prepared.",
                    "Shipped" => "Your order has been shipped.",
                    "Delivered" => "Your order has been delivered.",
                    "Cancelled" => "Your order has been cancelled.",
                    _ => "Order status is being updated."
                };
            }
        }
    }

}
