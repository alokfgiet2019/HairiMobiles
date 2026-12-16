
using HairiMobilesApp.Services;

namespace HairiMobilesApp.Views.Profile;

public partial class EditProfilePage : ContentPage
{
    private readonly CustomerAccountService _accountService;

    public EditProfilePage()
    {
        InitializeComponent();

        _accountService = new CustomerAccountService();

        LoadProfile();
    }

    private void LoadProfile()
    {
        var profile = _accountService.GetProfile();

        // Use saved profile details, with login preferences as fallback.
        FullNameEntry.Text = string.IsNullOrWhiteSpace(profile.FullName)
            ? Preferences.Get("CustomerName", "")
            : profile.FullName;

        MobileNumberEntry.Text = string.IsNullOrWhiteSpace(profile.MobileNumber)
            ? Preferences.Get("CustomerPhone", "")
            : profile.MobileNumber;

        EmailEntry.Text = profile.EmailAddress;

        if (profile.DateOfBirth.HasValue)
        {
            DateOfBirthPicker.Date = profile.DateOfBirth.Value;
        }
        else
        {
            DateOfBirthPicker.Date = DateTime.Today;
        }

        if (!string.IsNullOrWhiteSpace(profile.Gender))
        {
            GenderPicker.SelectedItem = profile.Gender;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string fullName = FullNameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(fullName))
        {
            await DisplayAlert(
                "Name Required",
                "Please enter your full name.",
                "OK");

            return;
        }

        if (!string.IsNullOrWhiteSpace(email) &&
            (!email.Contains('@') ||
             !email.Contains('.') ||
             email.Contains(' ')))
        {
            await DisplayAlert(
                "Invalid Email",
                "Please enter a valid email address.",
                "OK");

            return;
        }

        var profile = _accountService.GetProfile();

        profile.FullName = fullName;
        profile.MobileNumber = MobileNumberEntry.Text?.Trim() ?? "";
        profile.EmailAddress = email;
        profile.DateOfBirth = DateOfBirthPicker.Date;
        profile.Gender = GenderPicker.SelectedItem?.ToString() ?? "";

        _accountService.SaveProfile(profile);

        // Update the name displayed on the Profile page.
        Preferences.Set("CustomerName", fullName);

        await DisplayAlert(
            "Profile Updated",
            "Your profile details have been updated successfully.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
