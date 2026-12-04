using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseWebApp.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }
        [Required]
        public int VenueID { get; set; }
        [Required]
        public int EventID { get; set; }
        [Required]
        public int AgentID { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public Venue? Venue { get; set; }
        public Event? Event { get; set; }
        [ForeignKey("AgentID")]
        public BookingAgent? BookingAgent { get; set; }

    }
}
