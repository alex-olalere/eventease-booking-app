using EventEaseWebApp.Data;
using EventEaseWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEaseWebApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }
       public IActionResult List()
        {
            var bookings = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .Include(b => b.BookingAgent)
                .ToList();
            return View(bookings);
        }
        public IActionResult Create()
        {
            ViewBag.Venue = new SelectList(_context.Venues, "VenueID", "Name");
            ViewBag.Event = new SelectList(_context.Events, "EventID", "Name");
            ViewBag.BookingAgent = new SelectList(_context.BookingAgents, "AgentID", "Name");

            return View();
        }
        [HttpPost]
        public IActionResult Create(Booking booking)
        {
            if(ModelState.IsValid)
            {
                bool isDoubleBooking = _context.Bookings.Any(b =>
                    b.VenueID == booking.VenueID &&
                    booking.StartDate <= b.EndDate &&
                    booking.EndDate >= b.StartDate
                );
                if (isDoubleBooking)
                {
                    ModelState.AddModelError("", "The Venue you choose has already been booked for the selceted time range.");
                    return View(booking);  //I dont want it to return view i want the page to be refreshed
                }
                
                _context.Bookings.Add(booking);
                _context.SaveChanges();
                return RedirectToAction("List");
            }
            ViewBag.Venue = new SelectList(_context.Venues, "VenueID", "Name");
            ViewBag.Event = new SelectList(_context.Events, "EventID", "Name");
            ViewBag.BookingAgent = new SelectList(_context.BookingAgents, "AgentID", "Name");

            return View(booking);
        }
        public IActionResult Edit(int id) 
        {
            var booking = _context.Bookings.Find(id);
            if (booking == null)
                return NotFound();
            ViewBag.Venue = new SelectList(_context.Venues, "VenueID", "Name");
            ViewBag.Event = new SelectList(_context.Events, "EventID", "Name");
            ViewBag.BookingAgent = new SelectList(_context.BookingAgents, "AgentID", "Name");

            return View(booking);
        }
        [HttpPost]
        public IActionResult Edit (Booking booking)
        {
            if (ModelState.IsValid) 
            {
                _context.Bookings.Update(booking);
                _context.SaveChanges();
                return RedirectToAction("List");
            }
            ViewBag.Venue = new SelectList(_context.Venues, "VenueID", "Name");
            ViewBag.Event = new SelectList(_context.Events, "EventID", "Name");
            ViewBag.BookingAgent = new SelectList(_context.BookingAgents, "AgentID", "Name");

            return View(booking);
        }
        public IActionResult Delete(int id)
        {
            var bookings = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .Include(b => b.BookingAgent)
                .FirstOrDefault(b => b.BookingID == id);
            if (bookings == null)
                return NotFound();

            return View(bookings);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var booking = _context.Bookings.Find(id);
                _context.Bookings.Remove(booking);
                _context.SaveChanges();

                return RedirectToAction("List");
            }

        }
}
