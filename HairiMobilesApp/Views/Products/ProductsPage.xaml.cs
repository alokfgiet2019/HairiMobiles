
using HairiMobilesApp.Models;

namespace HairiMobilesApp.Views.Products;

public partial class ProductsPage : ContentPage
{
    public ProductsPage()
    {
        InitializeComponent();
    }

    private async void OnProductTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is Product selectedProduct)
        {
            await Shell.Current.GoToAsync(
                "productdetails",
                new Dictionary<string, object>
                {
                    ["Product"] = selectedProduct
                });
        }
    }
}
