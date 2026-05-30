using System.ComponentModel.DataAnnotations;

namespace Restaurant.DTOs
{
    public class TableRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter the number for this table!")]
        public int TableNumber { get; set; }
        [Required(ErrorMessage = "Please enter the max amount of people for this table!")]
        public int Capacity { get; set; }
        public List<BookingRequest> Bookings { get; set; } = new();
    }
}
