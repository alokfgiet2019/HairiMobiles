
using System.Collections.ObjectModel;

namespace HairiMobilesApp.Views.Home;

public partial class HomePage : ContentPage
{
    public ObservableCollection<HomeBanner> Banners { get; } = new();

    public HomePage()
    {
        InitializeComponent();

        Banners.Add(new HomeBanner
        {
            Tag = "SMARTPHONE COLLECTION",
            Title = "Find Your Next Phone",
            Subtitle = "Explore available smartphones at Hairi Mobiles.",
            ButtonText = "Explore Mobiles",
            Icon = "📱",
            BackgroundColor = Color.FromArgb("#10265C"),
            TextColor = Colors.White,
            AccentColor = Color.FromArgb("#FFE500"),
            ButtonTextColor = Color.FromArgb("#10265C"),
            Target = "mobiles"
        });

        Banners.Add(new HomeBanner
        {
            Tag = "MOBILE ACCESSORIES",
            Title = "Upgrade Your Setup",
            Subtitle = "Discover chargers, earphones, covers and more.",
            ButtonText = "Shop Accessories",
            Icon = "🎧",
            BackgroundColor = Color.FromArgb("#2874F0"),
            TextColor = Colors.White,
            AccentColor = Color.FromArgb("#FFE500"),
            ButtonTextColor = Color.FromArgb("#10265C"),
            Target = "accessories"
        });

        Banners.Add(new HomeBanner
        {
            Tag = "MOBILE REPAIR SERVICE",
            Title = "Need a Repair?",
            Subtitle = "Book a repair for your mobile device.",
            ButtonText = "Book Repair",
            Icon = "🔧",
            BackgroundColor = Color.FromArgb("#155B55"),
            TextColor = Colors.White,
            AccentColor = Color.FromArgb("#FFE500"),
            ButtonTextColor = Color.FromArgb("#10265C"),
            Target = "repair"
        });

        BindingContext = this;
    }

    private async void OnBannerClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is HomeBanner banner)
        {
            await NavigateToTarget(banner.Target);
        }
    }

    private async Task NavigateToTarget(string target)
    {
        switch (target)
        {
            case "mobiles":
                await Shell.Current.GoToAsync("//products");
                break;

            case "accessories":
                await Shell.Current.GoToAsync("//accessories");
                break;

            case "repair":
                await Shell.Current.GoToAsync("//repair");
                break;
        }
    }

    private async void OnMobilesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//products");
    }

    private async void OnAccessoriesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//accessories");
    }

    private async void OnRepairClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//repair");
    }

    private async void OnTrackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//track");
    }
}

public class HomeBanner
{
    public string Tag { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;

    public Color BackgroundColor { get; set; } = Colors.Blue;
    public Color TextColor { get; set; } = Colors.White;
    public Color AccentColor { get; set; } = Colors.Yellow;
    public Color ButtonTextColor { get; set; } = Colors.Black;
}
