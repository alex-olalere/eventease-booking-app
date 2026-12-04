using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseWebApp.Models
{
    public class Booking_list
    {
       
        public int BookingID { get; set; }
       
        public string EventName { get; set; }
        public string EventType { get; set; }
        public string VenueName { get; set; }
     
        public string AgentName { get; set; }
       
        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }
    }
}
