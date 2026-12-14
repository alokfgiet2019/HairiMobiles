using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesApp.Models
{

    public class SavedAddress
    {
        public string AddressId { get; set; } = Guid.NewGuid().ToString();

        public string AddressType { get; set; } = "Home";

        public string FullName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public string StreetAddress { get; set; } = string.Empty;

        public string VillageOrLocality { get; set; } = string.Empty;

        public string PostOffice { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string PinCode { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
    }

}
