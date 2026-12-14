
namespace HairiMobilesApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                "login",
                typeof(HairiMobilesApp.Views.Profile.LoginPage));

            Routing.RegisterRoute(
                "editprofile",
                typeof(HairiMobilesApp.Views.Profile.EditProfilePage));

            Routing.RegisterRoute(
                "savedaddresses",
                typeof(HairiMobilesApp.Views.Profile.SavedAddressesPage));

            Routing.RegisterRoute(
                "about",
                typeof(HairiMobilesApp.Views.Profile.AboutPage));

            Routing.RegisterRoute(
                "productdetails",
                typeof(HairiMobilesApp.Views.Products.ProductDetailsPage));

            Routing.RegisterRoute(
                "accessorydetails",
                typeof(HairiMobilesApp.Views.Accessories.AccessoryDetailsPage));

            Routing.RegisterRoute(
                "cart",
                typeof(HairiMobilesApp.Views.Cart.CartPage));

            Routing.RegisterRoute(
                "myorders",
                typeof(HairiMobilesApp.Views.Cart.MyOrdersPage));

            Routing.RegisterRoute(
                "checkout",
                typeof(HairiMobilesApp.Views.Cart.CheckoutPage));

            Routing.RegisterRoute(
                "trackrepair",
                typeof(HairiMobilesApp.Views.Repair.TrackRepairPage));

            Routing.RegisterRoute(
                "trackorder",
                typeof(HairiMobilesApp.Views.Repair.TrackOrderPage));

            Routing.RegisterRoute(
                "profile",
                typeof(HairiMobilesApp.Views.Profile.ProfilePage));
        }

        private async void OnCartClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("cart");
        }

        private async void OnMyOrdersClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("myorders");
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("profile");
        }
    }
}
