
namespace HairiMobilesApp.Views.Profile;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateProfile();
    }

    private void UpdateProfile()
    {
        bool isLoggedIn = Preferences.Get("IsLoggedIn", false);

        if (isLoggedIn)
        {
            string customerName = Preferences.Get("CustomerName", "Customer");
            string phoneNumber = Preferences.Get("CustomerPhone", "");

            CustomerNameLabel.Text = $"Welcome, {customerName}";
            CustomerPhoneLabel.Text = phoneNumber;

            LoginButton.IsVisible = false;
            LogoutButton.IsVisible = true;
        }
        else
        {
            CustomerNameLabel.Text = "Welcome to Hairi Mobiles";
            CustomerPhoneLabel.Text = "Login to manage your account";

            LoginButton.IsVisible = true;
            LogoutButton.IsVisible = false;
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("login");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        Preferences.Remove("IsLoggedIn");
        Preferences.Remove("CustomerName");
        Preferences.Remove("CustomerPhone");

        UpdateProfile();

        await DisplayAlert(
            "Logout Successful",
            "You have been logged out successfully.",
            "OK");
    }

    private async void OnMyOrdersClicked(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("myorders");
    }

    private async void OnRepairBookingsClicked(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("trackrepair");
    }

    private async void OnAddressesClicked(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("savedaddresses");
    }

    private async void OnPersonalProfileClicked(object sender, TappedEventArgs e)
    {
        if (!Preferences.Get("IsLoggedIn", false))
        {
            bool login = await DisplayAlert(
                "Login Required",
                "Please login to manage your personal profile.",
                "Login",
                "Cancel");

            if (login)
                await Shell.Current.GoToAsync("login");

            return;
        }

        await Shell.Current.GoToAsync("editprofile");
    }

    private async void OnSupportClicked(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Help & Support",
            "Please visit Hairi Mobile Repairing Center, Bagiya Chauraha, Diyara Road.",
            "OK");
    }


    private async void OnAboutClicked(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("about");
    }


}
