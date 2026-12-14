using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesApp.Models
{
    public class CustomerProfile
    {
        public string FullName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string EmailAddress { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;
    }
}
