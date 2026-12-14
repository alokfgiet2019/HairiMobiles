
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Profile;

public partial class SavedAddressesPage : ContentPage
{
    private readonly CustomerAccountService _accountService;

    public SavedAddressesPage()
    {
        InitializeComponent();

        _accountService = new CustomerAccountService();

        LoadAddresses();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadAddresses();
    }

    private void LoadAddresses()
    {
        AddressesCollectionView.ItemsSource =
            _accountService.GetAddresses();
    }

    private async void OnAddAddressClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddEditAddressPage());
    }

    private async void OnEditAddressClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not SavedAddress address)
        {
            return;
        }

        await Navigation.PushAsync(new AddEditAddressPage(address));
    }

    private async void OnDeleteAddressClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not SavedAddress address)
        {
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Address",
            "Are you sure you want to delete this address?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        _accountService.DeleteAddress(address.AddressId);

        LoadAddresses();

        await DisplayAlert(
            "Address Deleted",
            "The address has been deleted.",
            "OK");
    }

    private async void OnSetDefaultClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not SavedAddress address)
        {
            return;
        }

        _accountService.SetDefaultAddress(address.AddressId);

        LoadAddresses();

        await DisplayAlert(
            "Default Address Updated",
            "Your default address has been updated.",
            "OK");
    }
}
