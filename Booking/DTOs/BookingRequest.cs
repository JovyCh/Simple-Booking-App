using System.ComponentModel.DataAnnotations;

namespace Restaurant.DTOs
{
    public class BookingRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "We need your name to hold the table.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "An email is required for confirmation.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "A phone number is required in case of delays.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string CustomerNumber { get; set; } = string.Empty;

        [Required]
        [Range(1, 10, ErrorMessage = "We can only accept online bookings for 1 to 10 people.")]
        public int PartySize { get; set; } = 2;

        [Required(ErrorMessage = "Please select a time slot.")]
        public DateTime? StartTime { get; set; }
        [Required(ErrorMessage = "Please select a date slot.")]
        public DateTime? ReservationDate { get; set; }

        [StringLength(500)]
        public string? SpecialRequests { get; set; }
        public DateTime? EndTime { get; internal set; }
        public object TableNumber { get; internal set; }
    }
}