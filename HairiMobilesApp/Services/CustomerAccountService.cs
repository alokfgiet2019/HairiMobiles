using HairiMobilesApp.Models;
using System.Text.Json;



namespace HairiMobilesApp.Services
{
    public class CustomerAccountService
    {
        private const string ProfileKey = "CustomerProfileData";
        private const string AddressesKey = "CustomerSavedAddresses";

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        // Get customer profile
        public CustomerProfile GetProfile()
        {
            string data = Preferences.Get(ProfileKey, string.Empty);

            if (string.IsNullOrWhiteSpace(data))
                return new CustomerProfile();

            try
            {
                return JsonSerializer.Deserialize<CustomerProfile>(
                    data, _jsonOptions) ?? new CustomerProfile();
            }
            catch
            {
                return new CustomerProfile();
            }
        }

        // Save or update customer profile
        public void SaveProfile(CustomerProfile profile)
        {
            string data = JsonSerializer.Serialize(profile, _jsonOptions);
            Preferences.Set(ProfileKey, data);
        }

        // Get all saved addresses
        public List<SavedAddress> GetAddresses()
        {
            string data = Preferences.Get(AddressesKey, string.Empty);

            if (string.IsNullOrWhiteSpace(data))
                return new List<SavedAddress>();

            try
            {
                return JsonSerializer.Deserialize<List<SavedAddress>>(
                    data, _jsonOptions) ?? new List<SavedAddress>();
            }
            catch
            {
                return new List<SavedAddress>();
            }
        }

        // Add a new address or update an existing address
        public void SaveAddress(SavedAddress address)
        {
            var addresses = GetAddresses();

            var existingAddress = addresses.FirstOrDefault(
                a => a.AddressId == address.AddressId);

            if (address.IsDefault)
            {
                foreach (var item in addresses)
                    item.IsDefault = false;
            }

            if (existingAddress != null)
            {
                addresses.Remove(existingAddress);
            }

            if (addresses.Count == 0)
                address.IsDefault = true;

            addresses.Add(address);

            SaveAddresses(addresses);
        }

        // Delete an address
        public void DeleteAddress(string addressId)
        {
            var addresses = GetAddresses();

            var address = addresses.FirstOrDefault(
                a => a.AddressId == addressId);

            if (address == null)
                return;

            bool wasDefault = address.IsDefault;

            addresses.Remove(address);

            if (wasDefault && addresses.Count > 0)
                addresses[0].IsDefault = true;

            SaveAddresses(addresses);
        }

        // Set an address as default
        public void SetDefaultAddress(string addressId)
        {
            var addresses = GetAddresses();

            foreach (var address in addresses)
            {
                address.IsDefault = address.AddressId == addressId;
            }

            SaveAddresses(addresses);
        }

        // Save complete address list
        private void SaveAddresses(List<SavedAddress> addresses)
        {
            string data = JsonSerializer.Serialize(addresses, _jsonOptions);
            Preferences.Set(AddressesKey, data);
        }
    }

}
