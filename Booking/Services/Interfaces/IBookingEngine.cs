using Restaurant.DTOs;

namespace Restaurant.Services.Interfaces
{
    public interface IBookingEngine
    {
        public List<DateTime> GenerateTimeSlots(BookingRequest bookingRequest, List<BookingRequest> _allBookings, bool isEditing, int selectedBookingId);
    }
}
