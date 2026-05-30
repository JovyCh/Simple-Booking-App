using Restaurant.Components.Pages.Booking;
using Restaurant.DTOs;
using Restaurant.Services.Interfaces;

namespace Restaurant.Services
{
    public class BookingEngine : IBookingEngine
    {

        public List<DateTime> GenerateTimeSlots(BookingRequest bookingRequest, List<BookingRequest> _allBookings, bool isEditing, int selectedBookingId)
        {
            var availableSlots = new List<DateTime>();

            DateTime selectedDate = bookingRequest.ReservationDate ?? DateTime.Today;

            DateTime slotTracker = selectedDate.Date.AddHours(15);
            DateTime endTime = selectedDate.Date.AddHours(21);

            var takenSlots = _allBookings?
                    .Where(b => b.ReservationDate?.Date == selectedDate.Date
                             && b.StartTime.HasValue
                             && (!isEditing || b.Id != selectedBookingId))
                    .Select(b => b.StartTime.Value.TimeOfDay)
                    .ToList() ?? new List<TimeSpan>();

            while (slotTracker <= endTime)
            {
                if (!takenSlots.Contains(slotTracker.TimeOfDay))
                {
                    availableSlots.Add(slotTracker);
                }

                slotTracker = slotTracker.AddHours(1);
            }
            return availableSlots;
        }
    }
}
