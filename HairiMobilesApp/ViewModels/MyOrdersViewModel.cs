using HairiMobilesApp.Models;
using HairiMobilesApp.Services;
using System.Collections.ObjectModel;

namespace HairiMobilesApp.ViewModels
{

    public class MyOrdersViewModel : ViewModelBase
    {
        private readonly OrderService _orderService;

        public ObservableCollection<Order> Orders { get; } = new();

        public MyOrdersViewModel()
        {
            _orderService = new OrderService();
            LoadOrders();
        }

        public void LoadOrders()
        {
            Orders.Clear();

            foreach (var order in _orderService.GetOrders())
            {
                Orders.Add(order);
            }
        }
    }

}
