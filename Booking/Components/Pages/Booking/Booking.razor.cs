using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Restaurant.DTOs;
using Restaurant.Services.Interfaces;

namespace Restaurant.Components.Pages.Booking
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

        private IEnumerable<BookingRequest>? bookings;
        protected override async Task OnInitializedAsync()
        {
            editContext = new EditContext(bookingRequest);

            await loadBookings();

            GenerateTimeSlots();
        }

        private async Task HandleBooking()
        {
            Console.WriteLine($"Booking for {bookingRequest.CustomerName}");
            errorMessage = "";

            bool success = await bookingService.CreateBookingAsync(bookingRequest);

            if (success)
            {
                navManager.NavigateTo("/");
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
                bookings = await bookingService.GetAllBookingsAsync();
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

            DateTime startTime = DateTime.Today.AddHours(15);

            DateTime endTime = DateTime.Today.AddHours(21);

            while (startTime <= endTime)
            {
                availableSlots.Add(startTime);
                startTime = startTime.AddHours(1);
            }
        }

        private void SelectTime(DateTime time)
        {
            bookingRequest.StartTime = time;

            editContext?.NotifyFieldChanged(FieldIdentifier.Create(() => bookingRequest.StartTime));

            StateHasChanged();
        }
    }
}
