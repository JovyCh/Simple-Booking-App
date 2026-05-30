using System.Text.Json.Serialization;

namespace Restaurant.Models
{
    public class Table
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        [JsonIgnore]
        public List<Booking> Bookings { get; set; } = new();
    }
}
