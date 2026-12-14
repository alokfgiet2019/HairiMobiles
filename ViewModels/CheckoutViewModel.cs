
using HairiMobilesApp.Models;
using HairiMobilesApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HairiMobilesApp.ViewModels;

public class CheckoutViewModel : ViewModelBase
{
    private readonly CartService _cartService;
    private readonly OrderService _orderService;

    private readonly bool _isBuyNowCheckout;

    public ObservableCollection<CartItem> Items { get; } = new();

    private string _customerName = "";
    public string CustomerName
    {
        get => _customerName;
        set => SetProperty(ref _customerName, value);
    }

    private string _phoneNumber = "";
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => SetProperty(ref _phoneNumber, value);
    }

    private string _address = "";
    public string Address
    {
        get => _address;
        set => SetProperty(ref _address, value);
    }

    private decimal _totalAmount;
    public decimal TotalAmount
    {
        get => _totalAmount;
        set => SetProperty(ref _totalAmount, value);
    }

    public ICommand PlaceOrderCommand { get; }

    public CheckoutViewModel()
    {
        _cartService = new CartService();
        _orderService = new OrderService();

        // Check Buy Now item first
        var buyNowItem = _cartService.GetBuyNowItem();

        if (buyNowItem != null)
        {
            _isBuyNowCheckout = true;

            Items.Add(new CartItem
            {
                ProductId = buyNowItem.ProductId,
                Name = buyNowItem.Name,
                Image = buyNowItem.Image,
                Price = buyNowItem.Price,
                Quantity = buyNowItem.Quantity
            });

            TotalAmount = buyNowItem.TotalPrice;
        }
        else
        {
            _isBuyNowCheckout = false;

            foreach (var item in _cartService.GetItems())
            {
                Items.Add(new CartItem
                {
                    ProductId = item.ProductId,
                    Name = item.Name,
                    Image = item.Image,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            TotalAmount = _cartService.GetTotalAmount();
        }

        PlaceOrderCommand = new Command(PlaceOrder);
    }

    private async void PlaceOrder()
    {
        if (string.IsNullOrWhiteSpace(CustomerName) ||
            string.IsNullOrWhiteSpace(PhoneNumber) ||
            string.IsNullOrWhiteSpace(Address))
        {
            await Shell.Current.DisplayAlert(
                "Missing Details",
                "Please complete all required fields before placing your order.",
                "OK");
            return;
        }

        if (PhoneNumber.Length != 10 ||
            !PhoneNumber.All(char.IsDigit))
        {
            await Shell.Current.DisplayAlert(
                "Invalid Phone Number",
                "Please enter a valid 10-digit mobile number.",
                "OK");
            return;
        }

        if (Items.Count == 0)
        {
            await Shell.Current.DisplayAlert(
                "Empty Cart",
                "Your cart is currently empty. Please add items before proceeding to checkout.",
                "OK");
            return;
        }

        var order = new Order
        {
            CustomerName = CustomerName,
            PhoneNumber = PhoneNumber,
            Address = Address,

            Items = Items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                Name = item.Name,
                Image = item.Image,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList(),

            TotalAmount = TotalAmount
        };

        var result = _orderService.PlaceOrder(order);

        // Clear only the source used for checkout
        if (_isBuyNowCheckout)
        {
            _cartService.ClearBuyNowItem();
        }
        else
        {
            _cartService.ClearCart();
        }

        await Shell.Current.DisplayAlert(
            "Order Placed Successfully",
            $"Thank you for shopping with Hairi Mobiles!\nYour order has been placed successfully.\nOrder Number: {result.OrderNumber}",
            "OK");

        await Shell.Current.GoToAsync("//home");
    }
}
