using EventEaseWebApp.Data;
using EventEaseWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using static Azure.Core.HttpHeader;

namespace EventEaseWebApp.Controllers
{
    public class BookingListController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookingListController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Code adapted from materials provided by:
        //Lecturer: Farshida wania
        //Course: CLDV6211 - Cloud development
        //Semester: 1

        //Modification made:
        //-changed variable names
        //- Added few codes
        public async Task<IActionResult> Index(string searchBooking, string eventType, DateTime? startDate, DateTime? endDate)
        {
            var eventTypes = await _context.EventTypes
                .Select(e => e.EventTypeName)
                .OrderBy(e => e)
                .ToListAsync();

            // Source - https://stackoverflow.com/a/14985891
            // Posted by Aniket Inge, modified by community. See post 'Timeline' for change history
            // Retrieved 2026-06-04, License - CC BY-SA 3.0

            ViewBag.EventTypes = new SelectList(eventTypes.Select(e => new {Value =e, Text = e}), "Value", "Text", eventType);

            ViewBag.CurrentSearch = searchBooking;
            ViewBag.CurrentEventType = eventType;
            ViewBag.CurrentStartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentEndDate = endDate?.ToString("yyyy-MM-dd");

            var bookinglists = from b in _context.Booking_list select b;

            if (!string.IsNullOrEmpty(searchBooking))
            {
                bookinglists = bookinglists.Where(b =>
                b.EventName.Contains(searchBooking) ||
                b.BookingID.ToString().Contains(searchBooking)
                );
            }
            if (!string.IsNullOrEmpty(eventType))
            {
                bookinglists = bookinglists.Where(b => b.EventType.Contains(eventType));
            }
            if (startDate.HasValue && endDate.HasValue)
            {
                bookinglists = bookinglists.Where(b => b.StartDate >= startDate.Value && b.EndDate <= endDate.Value);
            }
            return View(await bookinglists.ToListAsync());
        }
    }
}
