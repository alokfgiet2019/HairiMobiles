using HairiMobilesApp.Models;

namespace HairiMobilesApp.Services
{


    public class RepairService
    {
        private static readonly List<RepairBooking> _bookings = new();

        public RepairBooking CreateBooking(RepairBooking booking)
        {
            booking.Id = _bookings.Count + 1;

            booking.BookingNumber =
                "HM" + DateTime.Now.ToString("yyyyMMddHHmmss");

            booking.Status = "Received";

            booking.BookingDate = DateTime.Now;

            _bookings.Add(booking);

            return booking;
        }

        public List<RepairBooking> GetBookings()
        {
            return _bookings.ToList();
        }

        public RepairBooking? GetBookingByNumber(string bookingNumber)
        {
            return _bookings.FirstOrDefault(
                x => x.BookingNumber.Equals(
                    bookingNumber,
                    StringComparison.OrdinalIgnoreCase));
        }
    }

}
