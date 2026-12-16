
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Profile;

public partial class AddEditAddressPage : ContentPage
{
    private readonly CustomerAccountService _accountService;
    private readonly SavedAddress _address;
    private readonly bool _isEditMode;

    public AddEditAddressPage(SavedAddress? address = null)
    {
        InitializeComponent();

        _accountService = new CustomerAccountService();

        _isEditMode = address != null;
        _address = address ?? new SavedAddress();

        LoadAddressDetails();
    }

    private void LoadAddressDetails()
    {
        PageHeadingLabel.Text = _isEditMode
            ? "Edit Address"
            : "Add New Address";

        SaveAddressButton.Text = _isEditMode
            ? "Update Address"
            : "Save Address";

        FullNameEntry.Text = _address.FullName;
        MobileEntry.Text = _address.MobileNumber;
        HouseNumberEntry.Text = _address.HouseNumber;
        StreetEntry.Text = _address.StreetAddress;
        LocalityEntry.Text = _address.VillageOrLocality;
        PostOfficeEntry.Text = _address.PostOffice;
        DistrictEntry.Text = _address.District;
        StateEntry.Text = _address.State;
        PinCodeEntry.Text = _address.PinCode;

        AddressTypePicker.SelectedItem =
            string.IsNullOrWhiteSpace(_address.AddressType)
                ? "Home"
                : _address.AddressType;

        DefaultAddressCheckBox.IsChecked = _address.IsDefault;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string fullName = FullNameEntry.Text?.Trim() ?? "";
        string mobile = MobileEntry.Text?.Trim() ?? "";
        string house = HouseNumberEntry.Text?.Trim() ?? "";
        string street = StreetEntry.Text?.Trim() ?? "";
        string locality = LocalityEntry.Text?.Trim() ?? "";
        string postOffice = PostOfficeEntry.Text?.Trim() ?? "";
        string district = DistrictEntry.Text?.Trim() ?? "";
        string state = StateEntry.Text?.Trim() ?? "";
        string pinCode = PinCodeEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(fullName) ||
            mobile.Length != 10 || !mobile.All(char.IsDigit) ||
            string.IsNullOrWhiteSpace(house) ||
            string.IsNullOrWhiteSpace(street) ||
            string.IsNullOrWhiteSpace(locality) ||
            string.IsNullOrWhiteSpace(postOffice) ||
            string.IsNullOrWhiteSpace(district) ||
            string.IsNullOrWhiteSpace(state) ||
            pinCode.Length != 6 || !pinCode.All(char.IsDigit) ||
            AddressTypePicker.SelectedItem == null)
        {
            await DisplayAlert(
                "Invalid Details",
                "Please complete all fields. Enter a valid 10-digit mobile number and 6-digit PIN code.",
                "OK");

            return;
        }

        _address.FullName = fullName;
        _address.MobileNumber = mobile;
        _address.AddressType = AddressTypePicker.SelectedItem.ToString()!;
        _address.HouseNumber = house;
        _address.StreetAddress = street;
        _address.VillageOrLocality = locality;
        _address.PostOffice = postOffice;
        _address.District = district;
        _address.State = state;
        _address.PinCode = pinCode;
        _address.IsDefault = DefaultAddressCheckBox.IsChecked;

        _accountService.SaveAddress(_address);

        await DisplayAlert(
            "Success",
            _isEditMode
                ? "Your address has been updated successfully."
                : "Your address has been saved successfully.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
