namespace HairiMobilesApp.Views.Cart;

public partial class MyOrdersPage : ContentPage
{
    public MyOrdersPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HairiMobilesApp.ViewModels.MyOrdersViewModel vm)
        {
            vm.LoadOrders();
        }
    }
}
