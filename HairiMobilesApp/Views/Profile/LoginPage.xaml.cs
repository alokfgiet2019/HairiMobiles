
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Profile;

public partial class LoginPage : ContentPage
{
    private const string DemoOtp = "123456";

    private readonly CustomerAccountService _accountService;

    public LoginPage()
    {
        InitializeComponent();

        _accountService = new CustomerAccountService();
    }

    private async void OnSendOtpClicked(object sender, EventArgs e)
    {
        string phoneNumber = PhoneEntry.Text?.Trim() ?? "";

        if (phoneNumber.Length != 10 ||
            !phoneNumber.All(char.IsDigit))
        {
            await DisplayAlert(
                "Invalid Mobile Number",
                "Please enter a valid 10-digit mobile number.",
                "OK");

            return;
        }

        OtpSection.IsVisible = true;
        SendOtpButton.IsVisible = false;

        OtpInfoLabel.Text = $"Demo OTP for {phoneNumber}: {DemoOtp}";

        await DisplayAlert(
            "Demo OTP",
            $"Your demo OTP is {DemoOtp}.",
            "OK");
    }

    private async void OnVerifyOtpClicked(object sender, EventArgs e)
    {
        string phoneNumber = PhoneEntry.Text?.Trim() ?? "";
        string customerName = NameEntry.Text?.Trim() ?? "";
        string enteredOtp = OtpEntry.Text?.Trim() ?? "";

        if (phoneNumber.Length != 10 ||
            !phoneNumber.All(char.IsDigit))
        {
            await DisplayAlert(
                "Invalid Mobile Number",
                "Please enter a valid 10-digit mobile number.",
                "OK");

            return;
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            await DisplayAlert(
                "Name Required",
                "Please enter your name to continue.",
                "OK");

            return;
        }

        if (enteredOtp.Length != 6 ||
            !enteredOtp.All(char.IsDigit) ||
            enteredOtp != DemoOtp)
        {
            await DisplayAlert(
                "Invalid OTP",
                "Please enter the correct 6-digit OTP.",
                "OK");

            return;
        }

        // Save login session
        Preferences.Set("IsLoggedIn", true);
        Preferences.Set("CustomerName", customerName);
        Preferences.Set("CustomerPhone", phoneNumber);

        // Save customer profile
        var profile = _accountService.GetProfile();

        profile.FullName = customerName;
        profile.MobileNumber = phoneNumber;

        _accountService.SaveProfile(profile);

        await DisplayAlert(
            "Login Successful",
            $"Welcome to Hairi Mobiles, {customerName}!",
            "OK");

        await Shell.Current.GoToAsync("..");
    }

    private void OnChangeNumberClicked(object sender, EventArgs e)
    {
        PhoneEntry.Text = "";
        NameEntry.Text = "";
        OtpEntry.Text = "";

        OtpSection.IsVisible = false;
        SendOtpButton.IsVisible = true;
    }
}
