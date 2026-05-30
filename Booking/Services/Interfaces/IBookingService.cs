using Restaurant.DTOs;

namespace Restaurant.Services.Interfaces
{
    public interface IBookingService
    {
        Task<bool> CreateBookingAsync(BookingRequest request);
        Task<IEnumerable<BookingRequest>> GetAllBookingsAsync();
        Task<bool> DeleteBookingAsync(int bookingId);
        Task<bool> updateBookingAsync(int bookingId, BookingRequest request);

        DateTime CalculateStandardDuration(DateTime? startTime, int partySize);
    }
}
