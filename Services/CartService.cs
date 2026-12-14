
using HairiMobilesApp.Models;

namespace HairiMobilesApp.Services;

public class CartService
{
    private static readonly List<CartItem> _items = new();

    public List<CartItem> GetItems()
    {
        return _items.ToList();
    }

    public void AddToCart(int productId, string name, decimal price, string image = "")
    {
        var item = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (item != null)
        {
            item.Quantity++;

            if (!string.IsNullOrWhiteSpace(image))
                item.Image = image;
        }
        else
        {
            _items.Add(new CartItem
            {
                ProductId = productId,
                Name = name,
                Image = image,
                Price = price,
                Quantity = 1
            });
        }
    }

    public void IncreaseQuantity(int productId)
    {
        var item = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (item != null)
            item.Quantity++;
    }

    public void DecreaseQuantity(int productId)
    {
        var item = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (item == null)
            return;

        if (item.Quantity > 1)
            item.Quantity--;
        else
            _items.Remove(item);
    }

    public void RemoveFromCart(int productId)
    {
        var item = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (item != null)
            _items.Remove(item);
    }

    public decimal GetTotalAmount()
    {
        return _items.Sum(x => x.TotalPrice);
    }

    public void ClearCart()
    {
        _items.Clear();
    }

    private static CartItem? _buyNowItem;

    public void SetBuyNowItem(
        int productId,
        string name,
        decimal price,
        string image = "")
    {
        _buyNowItem = new CartItem
        {
            ProductId = productId,
            Name = name,
            Image = image,
            Price = price,
            Quantity = 1
        };
    }

    public CartItem? GetBuyNowItem()
    {
        return _buyNowItem;
    }

    public void ClearBuyNowItem()
    {
        _buyNowItem = null;
    }
}
