using HairiMobilesApp.Models;

namespace HairiMobilesApp.Views.Accessories;

public partial class AccessoriesPage : ContentPage
{
	public AccessoriesPage()
	{
		InitializeComponent();
	}
    private async void OnAccessoryTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is Accessory selectedAccessory)
        {
            await Shell.Current.GoToAsync(
                "accessorydetails",
                new Dictionary<string, object>
                {
                    ["Accessory"] = selectedAccessory
                });
        }
    }
}