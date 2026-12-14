
using System.Windows.Input;
using System.Linq;
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.ViewModels;

public class AccessoriesViewModel : ViewModelBase
{
    private readonly AccessoryService _accessoryService;
    private readonly CartService _cartService;

    public List<Accessory> Accessories { get; set; }

    public ICommand AddToCartCommand { get; }
    public ICommand BuyNowCommand { get; }

    public AccessoriesViewModel()
    {
        _accessoryService = new AccessoryService();
        _cartService = new CartService();

        Accessories = _accessoryService.GetAccessories();

        AddToCartCommand = new Command<Accessory>(AddToCart);
        BuyNowCommand = new Command<Accessory>(BuyNow);
    }

    private async void AddToCart(Accessory? accessory)
    {
        if (accessory == null) return;

        string accessoryImage = accessory.Images?.FirstOrDefault(
            image => !string.IsNullOrWhiteSpace(image))
            ?? accessory.Image
            ?? "";

        _cartService.AddToCart(
            accessory.Id + 1000,
            accessory.Name,
            accessory.Price,
            accessoryImage);

        await Shell.Current.DisplayAlert(
    "Added to Cart",
    $"{accessory.Name} has been successfully added to your cart.",
    "Continue Shopping");
    }

    private async void BuyNow(Accessory? accessory)
    {
        if (accessory == null) return;

        string accessoryImage = accessory.Images?.FirstOrDefault(
            image => !string.IsNullOrWhiteSpace(image))
            ?? accessory.Image
            ?? "";

        _cartService.SetBuyNowItem(
            accessory.Id + 1000,
            accessory.Name,
            accessory.Price,
            accessoryImage);

        await Shell.Current.GoToAsync("checkout");
    }
}
