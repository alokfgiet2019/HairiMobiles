namespace HairiMobilesApp.Views.Cart;

public partial class CartPage : ContentPage
{
	public CartPage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HairiMobilesApp.ViewModels.CartViewModel vm)
        {
            vm.RefreshCart();
        }
    }
}