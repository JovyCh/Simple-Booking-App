using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.DTOs;
using Restaurant.Models;
using Restaurant.Services.Interfaces;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CreateBookingAsync(BookingRequest request)
    {
        if (request.ReservationDate == null || request.StartTime == null)
            return false;

        DateTime datePiece = request.ReservationDate.Value.Date;
        TimeSpan timePiece = request.StartTime.Value.TimeOfDay;

        DateTime startTime = datePiece.Add(timePiece);
        DateTime endTime = CalculateStandardDuration(request.StartTime, request.PartySize);

        var availableTable = await _context.Tables
            .Where(t => t.Capacity >= request.PartySize)
            .Where(t => !_context.Bookings.Any(b =>
                b.TableNumber == t.TableNumber &&
                ((startTime >= b.StartTime && startTime < b.EndTime) ||
                 (endTime > b.StartTime && endTime <= b.EndTime))))
            .FirstOrDefaultAsync();

        if (availableTable == null) return false;

        var newBooking = new Restaurant.Models.Booking
        {
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,     
            CustomerNumber = request.CustomerNumber,
            PartySize = request.PartySize,
            StartTime = startTime,
            EndTime = endTime,
            ReservationDate = datePiece,
            TableNumber = availableTable.TableNumber,
            Table = availableTable
        };

        Console.WriteLine($"👉 TRACE: Sending TableNumber value {newBooking.TableNumber} to SaveChanges.");

        _context.Bookings.Add(newBooking);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteBookingAsync(int bookingId)
    {
        int rowsAffected = await _context.Bookings
            .Where(b => b.Id == bookingId)
            .ExecuteDeleteAsync();

        return rowsAffected > 0;
    }

    public async Task<IEnumerable<BookingRequest>> GetAllBookingsAsync()
    {
        var dbBookings = await _context.Bookings
            .Include(b => b.Table)
            .ToListAsync();

        return dbBookings.Select(b => new BookingRequest
        {
            Id = b.Id,
            TableNumber = b.Table?.TableNumber ?? b.TableNumber, 
            ReservationDate = b.ReservationDate,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            PartySize = b.PartySize,
            CustomerName = b.CustomerName,
            CustomerNumber = b.CustomerNumber,
            CustomerEmail = b.CustomerEmail
        }).ToList(); 
    }

    public async Task<bool> updateBookingAsync(int bookingId, BookingRequest request)
    {
        var bookingExist = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (bookingExist == null)
        {
            return false;
        }

        bookingExist.CustomerName = request.CustomerName;
        bookingExist.CustomerEmail = request.CustomerEmail;  
        bookingExist.CustomerNumber = request.CustomerNumber;
        bookingExist.ReservationDate = request.ReservationDate;
        bookingExist.PartySize = request.PartySize;
        bookingExist.StartTime = request.StartTime;

        bookingExist.EndTime = CalculateStandardDuration(request.StartTime, request.PartySize);

        await _context.SaveChangesAsync();
        return true;
    }

    public DateTime CalculateStandardDuration(DateTime? startTime, int partySize)
    {
        if (!startTime.HasValue)
        {
            return DateTime.Now.AddMinutes(90);
        }
        if (partySize == 1)
        {
            return startTime.Value.AddMinutes(60);

        }
        if (partySize <= 2)
        {
            return startTime.Value.AddMinutes(90);
        }
        if (partySize <= 4)
        {
            return startTime.Value.AddMinutes(105);
        }

        return startTime.Value.AddHours(2);
    }
}