using System.ComponentModel.DataAnnotations;

namespace EventEaseWebApp.Models
{
    public class EventType
    {
        [Key]
        public int EventTypeID { get; set; }
        [Required]
        public string EventTypeName { get; set; }
        public ICollection<Event>? Events { get; set; }

    }
}
