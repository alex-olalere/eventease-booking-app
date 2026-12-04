using System.ComponentModel.DataAnnotations;

namespace EventEaseWebApp.Models
{
    public class BookingAgent
    {
        [Key]
        public int AgentID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        
        public String Phone { get; set; }
        public ICollection<Booking>? Bookings { get; set; }

    }
}
