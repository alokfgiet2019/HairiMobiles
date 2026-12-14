
namespace HairiMobilesApp.Views.Repair;

public partial class TrackOptionsPage : ContentPage
{
    public TrackOptionsPage()
    {
        InitializeComponent();
    }

    private async void OnTrackRepairClicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("trackrepair");
    }

    private async void OnTrackOrderClicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("trackorder");
    }
}
