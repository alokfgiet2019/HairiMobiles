
using System.Windows.Input;
using HairiMobilesApp.Services;

namespace HairiMobilesApp.ViewModels;

public class TrackRepairViewModel : ViewModelBase
{
    private readonly RepairService _repairService;

    private string _bookingNumber = "";
    private string _customerName = "";
    private string _mobileModel = "";
    private string _status = "";
    private string _message = "";

    public string BookingNumber
    {
        get => _bookingNumber;
        set => SetProperty(ref _bookingNumber, value);
    }

    public string CustomerName
    {
        get => _customerName;
        set => SetProperty(ref _customerName, value);
    }

    public string MobileModel
    {
        get => _mobileModel;
        set => SetProperty(ref _mobileModel, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand SearchCommand { get; }

    public TrackRepairViewModel()
    {
        _repairService = new RepairService();
        SearchCommand = new Command(SearchBooking);
    }

    private void SearchBooking()
    {
        if (string.IsNullOrWhiteSpace(BookingNumber))
        {
            Message = "Booking Number enter karein.";
            CustomerName = "";
            MobileModel = "";
            Status = "";
            return;
        }

        var booking = _repairService.GetBookingByNumber(
            BookingNumber.Trim());

        if (booking == null)
        {
            Message = "Booking nahi mili. Number check karein.";
            CustomerName = "";
            MobileModel = "";
            Status = "";
            return;
        }

        CustomerName = booking.CustomerName;
        MobileModel = booking.MobileBrand + " " + booking.MobileModel;
        Status = booking.Status;
        Message = "Booking mil gayi!";
    }
}
