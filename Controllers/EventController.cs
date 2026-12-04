using EventEaseWebApp.Data;
using EventEaseWebApp.Models;
using EventEaseWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEaseWebApp.Controllers
{
    public class EventController (ApplicationDbContext context, AzureBlobService azureblobService): Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly AzureBlobService _azureblobService = azureblobService;
       
        public async Task<IActionResult> List()
        {
            var events = await _context.Events
                .Include(e => e.EventType)
                .ToListAsync();
            return View(events);
        }
        public IActionResult Create()
        {
            // Source - https://stackoverflow.com/a/14985891
            // Posted by Aniket Inge, modified by community. See post 'Timeline' for change history
            // Retrieved 2026-06-04, License - CC BY-SA 3.0

            ViewBag.EventType = new SelectList(_context.EventTypes, "EventTypeID", "EventTypeName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventobj)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EventType = new SelectList(_context.EventTypes, "EventTypeID", "EventTypeName", eventobj.EventTypeID);
                return View(eventobj);
            }
            _context.Add(eventobj);
            try
            {
                //Code adapted from materials provided by:
                //Lecturer: Farshida wania
                //Course: CLDV6211 - Cloud development
                //Semester: 1

                //Modification made:
                //-changed variable names
                //- Added few codes

                if (eventobj.ImageFile != null && eventobj.ImageFile.Length > 0)
                {
                    string imageUrl = await azureblobService.UploadImageAsync(eventobj.ImageFile, "event-images");
                    eventobj.Image = imageUrl;
                }
                _context.Add(eventobj);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(List));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                ModelState.AddModelError(string.Empty, "An error occured while saving data.");
                return View(eventobj);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var eventobj = await _context.Events.FindAsync(id);
            if (eventobj == null)
            {
                return NotFound();
            }
            ViewBag.EventType = new SelectList(_context.EventTypes, "EventTypeID", "EventTypeName", eventobj.EventTypeID);
            return View(eventobj);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventID,Name,EventTypeID,Description,StartDate,EndDate,ImageFile")] Event eventobj)
        {
            if (id != eventobj.EventID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.EventType = new SelectList(_context.EventTypes, "EventTypeID", "EventTypeName", eventobj.EventTypeID);
                return View(eventobj);
            }
            var eventToUpdate = await _context.Events.FindAsync(id);
            try
            {
                // Source - https://stackoverflow.com/q/58168515
                // Posted by silvachathura, modified by community. See post 'Timeline' for change history
                // Retrieved 2026-05-07, License - CC BY-SA 4.0
                // Modification: changed variable name and the structure.

                eventToUpdate.Name = eventobj.Name;
                eventToUpdate.EventTypeID = eventobj.EventTypeID;
                eventToUpdate.Description = eventobj.Description;
                eventToUpdate.StartDate = eventobj.StartDate;
                eventToUpdate.EndDate = eventobj.EndDate;
                if (eventobj.ImageFile != null && eventobj.ImageFile.Length > 0)
                {
                    eventToUpdate.Image = await azureblobService.UploadImageAsync(eventobj.ImageFile, "event-images");
                }
                else
                {
                    eventToUpdate.Image = eventToUpdate.Image;
                }
                   
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(List));
            }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.EventID == eventobj.EventID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                
        }
   
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var eventobj = await _context.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(mbox => mbox.EventID == id);
            if (eventobj == null)
            {
                return NotFound();
            }
            bool hasActiveBookings = _context.Bookings.Any(b =>
               b.EventID == id &&
               b.EndDate >= DateTime.Now
           );
            //Code adapted from materials provided by:
            //Lecturer: Farshida wania
            //Course: CLDV6211 - Cloud development
            //Semester: 1

            //Modification made:
            //-changed the error message
            //- Added few codes
            if (hasActiveBookings)
            {
                TempData["Error"] = "Cannot delete an event with active bookings.";
                return RedirectToAction("List");
            }
            return View(eventobj);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventobj = await _context.Events.FindAsync(id);
            if (eventobj == null)
            {
                return NotFound();
            }
            _context.Events.Remove(eventobj);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(List));
        }
    }
}
