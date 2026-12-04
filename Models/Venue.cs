using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseWebApp.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public int Capacity { get; set; }
        
        public string? Image { get; set; }
        
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public ICollection<Booking>? Bookings { get; set; }

    }
}
