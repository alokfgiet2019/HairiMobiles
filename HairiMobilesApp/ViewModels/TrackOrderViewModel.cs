using HairiMobilesApp.Models;
using HairiMobilesApp.Services;
using System.Windows.Input;

namespace HairiMobilesApp.ViewModels
{

    public class TrackOrderViewModel : ViewModelBase
    {
        private readonly OrderService _orderService;

        private string _orderNumber = "";
        public string OrderNumber
        {
            get => _orderNumber;
            set => SetProperty(ref _orderNumber, value);
        }

        private Order? _order;
        public Order? Order
        {
            get => _order;
            set => SetProperty(ref _order, value);
        }

        private string _message = "";
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand SearchCommand { get; }

        public TrackOrderViewModel()
        {
            _orderService = new OrderService();
            SearchCommand = new Command(SearchOrder);
        }

        private void SearchOrder()
        {
            if (string.IsNullOrWhiteSpace(OrderNumber))
            {
                Message = "Please enter Order Number.";
                Order = null;
                return;
            }

            Order = _orderService.GetOrderByNumber(
                OrderNumber.Trim());

            Message = Order == null
                ? "Order nahi mila. Please check Order Number."
                : "";
        }
    }

}
