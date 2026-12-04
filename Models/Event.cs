using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseWebApp.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int? EventTypeID { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
        [ForeignKey("EventTypeID")]
        public EventType? EventType { get; set; }

    }
}
