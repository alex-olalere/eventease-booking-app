using Microsoft.EntityFrameworkCore;
using EventEaseWebApp.Models;

namespace EventEaseWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)    
            : base(options) 
        { 
        }
        public DbSet <Venue> Venues {  get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<BookingAgent> BookingAgents { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<EventType> EventTypes { get; set; }

        public DbSet<Booking_list> Booking_list { get; set; }

        //Code adapted from materials provided by:
        //Lecturer: Farshida wania
        //Course: CLDV6211 - Cloud development
        //Semester: 1

        //Modification made:
        //-Added more component such as HasNokey method and changed few argument names
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking_list>().HasNoKey().ToView("Booking_list");
        }
    }
}
