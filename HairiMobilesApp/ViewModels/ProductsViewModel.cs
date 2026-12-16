
using System.Windows.Input;
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;
using System.Linq;

namespace HairiMobilesApp.ViewModels;

public class ProductsViewModel : ViewModelBase
{
    private readonly ProductService _productService;
    private readonly CartService _cartService;

    public List<Product> Products { get; set; }

    public ICommand AddToCartCommand { get; }
    public ICommand BuyNowCommand { get; }

    public ProductsViewModel()
    {
        _productService = new ProductService();
        _cartService = new CartService();

        Products = _productService.GetProducts();

        AddToCartCommand = new Command<Product>(AddToCart);
        BuyNowCommand = new Command<Product>(BuyNow);
    }

    private async void AddToCart(Product? product)
    {
        if (product == null) return;

        string productImage = product.Images?.FirstOrDefault(
            image => !string.IsNullOrWhiteSpace(image))
            ?? product.Image
            ?? "";

        _cartService.AddToCart(
            product.Id,
            product.Name,
            product.Price,
            productImage);

        await Shell.Current.DisplayAlert(
        "Added to Cart",
        $"{product.Name} has been successfully added to your cart.",
        "Continue Shopping");
    }

    private async void BuyNow(Product? product)
    {
        if (product == null) return;

        string productImage = product.Images?.FirstOrDefault(
            image => !string.IsNullOrWhiteSpace(image))
            ?? product.Image
            ?? "";

        _cartService.SetBuyNowItem(
            product.Id,
            product.Name,
            product.Price,
            productImage);

        await Shell.Current.GoToAsync("checkout");
    }
}
