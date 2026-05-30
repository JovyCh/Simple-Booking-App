using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Restaurant.DTOs;
using Restaurant.Services.Interfaces;

namespace Restaurant.Components.Pages.Admin
{
    public partial class Booking
    {
        [Inject] public IBookingService bookingService { get; set; } = default!;
        [Inject] public NavigationManager navManager { get; set; } = default!;

        [SupplyParameterFromForm]
        private BookingRequest bookingRequest { get; set; } = new();
        private string errorMessage = "";

        private List<DateTime> availableSlots = new();
        private EditContext? editContext;

        private List<BookingRequest> _allBookings = new();

        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedBookingId;

        private string SearchTerm { get; set; } = string.Empty;

        private IEnumerable<BookingRequest> filteredBookings
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchTerm))
                {
                    return _allBookings;
                }

                var term = SearchTerm.Trim().ToLower();

                return _allBookings.Where(b =>
                    (b.CustomerName != null && b.CustomerName.ToLower().Contains(term)) ||
                    (b.CustomerEmail != null && b.CustomerEmail.ToLower().Contains(term)) ||
                    (b.CustomerNumber != null && b.CustomerNumber.Contains(term)) ||
                    b.TableNumber.ToString().Contains(term) ||
                    (b.ReservationDate?.ToShortDateString().Contains(term) ?? false) ||
                    (b.StartTime?.ToShortTimeString().ToLower().Contains(term) ?? false)
                );
            }
        }

        protected override async Task OnInitializedAsync()
        {
            editContext = new EditContext(bookingRequest);

            await loadBookings();

            GenerateTimeSlots();
        }

        private void openAddPanel()
        {
            isEditing = false;
            bookingRequest = new BookingRequest { PartySize = 2, ReservationDate = DateTime.Today };
            isAdding = true;
        }

        private void closePanels()
        {
            isAdding = false;
            isEditing = false;
            selectedBookingId = 0;
            errorMessage = "";
        }

        private async Task HandleBooking()
        {
            Console.WriteLine($"Booking for {bookingRequest.CustomerName}");
            errorMessage = "";

            bool success = await bookingService.CreateBookingAsync(bookingRequest);

            if (success)
            {
                closePanels();
                await loadBookings();
            }
            else
            {
                errorMessage = "Sorry, no tables are available for that time/party size.";
            }
        }

        private async Task loadBookings()
        {
            try
            {
                errorMessage = "";
                var data = await bookingService.GetAllBookingsAsync();

                // 🟢 CHANGED: Replaced the broken explicit cast with safe initialization mapping
                _allBookings = data?.ToList() ?? new List<BookingRequest>();
            }
            catch (Exception ex)
            {
                errorMessage = "Could not load tables. Please check your database server connectivity.";
                Console.WriteLine($"Fatal Load Exception: {ex.Message}");
            }
        }

        private void GenerateTimeSlots()
        {
            availableSlots.Clear();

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
        }

        private void SelectTime(DateTime time)
        {
            bookingRequest.StartTime = time;

            editContext?.NotifyFieldChanged(FieldIdentifier.Create(() => bookingRequest.StartTime));

            StateHasChanged();
        }

        private void prepareEdit(BookingRequest booking)
        {
            isAdding = false;
            selectedBookingId = booking.Id;

            bookingRequest = new BookingRequest
            {
                ReservationDate = booking.ReservationDate,
                PartySize = booking.PartySize,
                StartTime = booking.StartTime,
                CustomerName = booking.CustomerName,
                CustomerNumber = booking.CustomerNumber,
                CustomerEmail = booking.CustomerEmail
            };

            isEditing = true;
            GenerateTimeSlots();
        }

        private async Task handleUpdate()
        {
            errorMessage = "";
            bool success = await bookingService.updateBookingAsync(selectedBookingId, bookingRequest);

            if (success)
            {
                closePanels();
                await loadBookings();
            }
            else
            {
                errorMessage = "Failed to update table configuration in the database.";
            }
        }

        private async Task deleteBooking(int bookingId)
        {
            errorMessage = "";
            if (isEditing && selectedBookingId == bookingId) closePanels();

            try
            {
                bool success = await bookingService.DeleteBookingAsync(bookingId);

                if (success)
                {
                    await loadBookings();
                }
                else
                {
                    errorMessage = "Could not delete the booking. It might be linked to an active booking.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred while trying to delete the table.";
                Console.WriteLine($"Delete error: {ex.Message}");
            }
        }
    }
}