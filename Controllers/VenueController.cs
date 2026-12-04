using EventEaseWebApp.Data;
using EventEaseWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseWebApp.Services;


namespace EventEaseWebApp.Controllers
{
    public class VenueController(ApplicationDbContext context, AzureBlobService azureblobService) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly AzureBlobService _azureblobService = azureblobService;
        public async Task <IActionResult> List(string availabilityFilter)
        {
            //Code adapted from materials provided by:
            //Lecturer: Farshida wania
            //Course: CLDV6211 - Cloud development
            //Semester: 1

            //Modification made:
            //-changed variable names
            //- Added few codes
            ViewBag.CurrentFilter = availabilityFilter;

            var venues =  _context.Venues.AsQueryable();
            var today = DateTime.Today;

            if(availabilityFilter == "available")
            {
                venues = venues.Where(v => !_context.Bookings.Any(b => b.VenueID == v.VenueID && b.StartDate <= today && b.EndDate >= today));
            }
            else if (availabilityFilter == "unavailable")
            {
                venues = venues.Where(v => _context.Bookings.Any(b => b.VenueID == v.VenueID && b.StartDate <= today && b.EndDate >= today));
            }

            return View( await venues.ToListAsync());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task  <IActionResult> Create(Venue venue)
        {
            if (!ModelState.IsValid)
            {
                return View(venue);
            }
            try
            {
                //Code adapted from materials provided by:
                //Lecturer: Farshida wania
                //Course: CLDV6211 - Cloud development
                //Semester: 1

                //Modification made:
                //-changed variable names
                //- Added few codes

                if (venue.ImageFile != null && venue.ImageFile.Length > 0)
                {
                    string imageUrl = await _azureblobService.UploadImageAsync(venue.ImageFile, "venue-images");
                    venue.Image = imageUrl;
                }
                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(List));
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Error: " + ex.Message);
                ModelState.AddModelError(string.Empty, "An error occured while saving venue.");
                return View(venue);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var venue = await _context.Venues.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }
            return View(venue);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueID,Name,Location,Capacity,ImageFile")]Venue venue)
        {
            if (id != venue.VenueID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(venue);
            }
            var venueToUpdate = await _context.Venues.FindAsync(id);
            try
            {
                // Source - https://stackoverflow.com/q/58168515
                // Posted by silvachathura, modified by community. See post 'Timeline' for change history
                // Retrieved 2026-05-07, License - CC BY-SA 4.0
                // Modification: changed variable name and the structure.

                venueToUpdate.Name = venue.Name;
                venueToUpdate.Location = venue.Location;
                venueToUpdate.Capacity = venue.Capacity;

                if (venue.ImageFile != null && venue.ImageFile.Length > 0)
                {
                    venueToUpdate.Image = await azureblobService.UploadImageAsync(venue.ImageFile, "venue-images");
                    
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(List));
            }
            catch(DbUpdateConcurrencyException)
            {
                if(!_context.Venues.Any(e => e.VenueID == venue.VenueID))
                {
                    return NotFound();
                }
                else
                { 
                    throw;
                }
            }      
               
        }
        public async Task<IActionResult>Delete(int? id)
        {
            
            if(id == null)
            {
                return NotFound();
            }
            var venue = await _context.Venues.FirstOrDefaultAsync(mbox => mbox.VenueID == id);
            if(venue == null)
            {
                return NotFound();
            }
            bool hasActiveBookings = _context.Bookings.Any(b =>
                b.VenueID == id &&
                b.EndDate >= DateTime.Now
            );
            //Code adapted from materials provided by:
            //Lecturer: Farshida wania
            //Course: CLDV6211 - Cloud development
            //Semester: 1

            //Modification made:
            //-changed error message
            //- Added few codes
            if (hasActiveBookings)
            {
                TempData["Error"] = "Cannot delete venue with active bookings.";
                return RedirectToAction("List");
            }
            return View(venue);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public  async Task<IActionResult>DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);
            if(venue == null)
            {
                return NotFound();
            }
            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(List));
        }
    }
}
