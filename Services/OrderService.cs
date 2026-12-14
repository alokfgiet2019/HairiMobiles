
using HairiMobilesApp.Models;

namespace HairiMobilesApp.Services;

public class OrderService
{
    private static readonly List<Order> _orders = new();

    public Order PlaceOrder(Order order)
    {
        order.Id = _orders.Count + 1;

        order.OrderNumber =
            "HMO" + Guid.NewGuid().ToString("N")[..10].ToUpper();

        order.OrderDate = DateTime.Now;
        order.Status = "Order Placed";

        _orders.Add(order);

        return order;
    }

    public List<Order> GetOrders()
    {
        return _orders.OrderByDescending(x => x.OrderDate).ToList();
    }

    public Order? GetOrderByNumber(string orderNumber)
    {
        return _orders.FirstOrDefault(
            x => x.OrderNumber.Equals(
                orderNumber,
                StringComparison.OrdinalIgnoreCase));
    }
}
