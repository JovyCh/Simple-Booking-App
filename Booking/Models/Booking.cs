using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Restaurant.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string CustomerEmail { get; set; } = string.Empty;
        [Required]
        [StringLength(20)]
        public string CustomerNumber { get; set; } = string.Empty;
        public int PartySize { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? ReservationDate { get; set; }
        public int TableNumber { get; set; }
        [ForeignKey("TableNumber")]
        [JsonIgnore]
        public Table? Table { get; set; }
    }
}
