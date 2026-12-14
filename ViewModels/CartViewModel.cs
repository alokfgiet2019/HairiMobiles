
using System.Collections.ObjectModel;
using System.Windows.Input;
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.ViewModels;

public class CartViewModel : ViewModelBase
{
   
    private readonly CartService _cartService;

    public ObservableCollection<CartItem> Items { get; } = new();

    private decimal _totalAmount;

    public decimal TotalAmount
    {
        get => _totalAmount;
        set => SetProperty(ref _totalAmount, value);
    }

    public ICommand IncreaseCommand { get; }
    public ICommand DecreaseCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand CheckoutCommand { get; }

    public CartViewModel()
    {
        _cartService = new CartService();

        IncreaseCommand = new Command<int>(IncreaseItem);
        DecreaseCommand = new Command<int>(DecreaseItem);
        RemoveCommand = new Command<int>(RemoveItem);
        CheckoutCommand = new Command(async () =>
        {
            if (Items.Count == 0)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert(
                    "Empty Cart",
                    "Pehle cart mein products add karein.",
                    "OK");
                return;
            }

            await Shell.Current.GoToAsync("checkout");
        });


        RefreshCart();
    }

    public void RefreshCart()
    {
        Items.Clear();

        foreach (var item in _cartService.GetItems())
        {
            Items.Add(item);
        }

        TotalAmount = _cartService.GetTotalAmount();
    }

    private void IncreaseItem(int productId)
    {
        _cartService.IncreaseQuantity(productId);
        RefreshCart();
    }

    private void DecreaseItem(int productId)
    {
        _cartService.DecreaseQuantity(productId);
        RefreshCart();
    }

    private void RemoveItem(int productId)
    {
        _cartService.RemoveFromCart(productId);
        RefreshCart();
    }
}
