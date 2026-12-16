using HairiMobilesApp.Models;
using HairiMobilesApp.Services;
using System.Windows.Input;


namespace HairiMobilesApp.ViewModels
{

    public class RepairBookingViewModel
    {
        private readonly RepairService _repairService;

        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string MobileBrand { get; set; } = "";
        public string MobileModel { get; set; } = "";
        public string Problem { get; set; } = "";

        public string Message { get; set; } = "";

        public ICommand SubmitCommand { get; }

        public RepairBookingViewModel()
        {
            _repairService = new RepairService();

            SubmitCommand = new Command(SubmitBooking);
        }

        private async void SubmitBooking()
        {
            if (string.IsNullOrWhiteSpace(CustomerName) ||
                string.IsNullOrWhiteSpace(PhoneNumber) ||
                string.IsNullOrWhiteSpace(MobileBrand) ||
                string.IsNullOrWhiteSpace(MobileModel) ||
                string.IsNullOrWhiteSpace(Problem))
            {
                Message = "Please saari details bharein.";
                return;
            }

            if (PhoneNumber.Length != 10 ||
                !PhoneNumber.All(char.IsDigit))
            {
                Message = "Please 10 digit mobile number likhein.";
                return;
            }

            var booking = new RepairBooking
            {
                CustomerName = CustomerName,
                PhoneNumber = PhoneNumber,
                MobileBrand = MobileBrand,
                MobileModel = MobileModel,
                Problem = Problem
            };

            var result = _repairService.CreateBooking(booking);

            await Application.Current!.Windows[0].Page!.DisplayAlert(
                "Booking Successful",
                $"Aapki booking ho gayi hai.\nBooking Number: {result.BookingNumber}",
                "OK");

            CustomerName = "";
            PhoneNumber = "";
            MobileBrand = "";
            MobileModel = "";
            Problem = "";
        }
    }

}
