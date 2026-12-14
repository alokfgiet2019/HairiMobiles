using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesApp.Models
{

    public class RepairBooking
    {
        public int Id { get; set; }

        public string BookingNumber { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string MobileBrand { get; set; } = string.Empty;

        public string MobileModel { get; set; } = string.Empty;

        public string Problem { get; set; } = string.Empty;

        public string Status { get; set; } = "Received";

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }

}
