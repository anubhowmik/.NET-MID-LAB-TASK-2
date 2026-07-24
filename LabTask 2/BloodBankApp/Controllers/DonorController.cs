using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankApp.Models;

namespace BloodBankApp.Controllers
{
    public class DonorController : Controller
    {
        private readonly BloodBankDBContext _context;

        public DonorController(BloodBankDBContext context)
        {
            _context = context;
        }

        // GET: /Donor
        public async Task<IActionResult> Index()
        {
            var donors = await _context.Donors.ToListAsync();
            return View(donors);
        }

        // GET: /Donor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(d => d.DonorId == id);

            if (donor == null) return NotFound();

            return View(donor);
        }

        // GET: /Donor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Donor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Donor donor)
        {
            // ---- Server-side validation only (no client-side JS validation used anywhere) ----
            if (string.IsNullOrWhiteSpace(donor.FullName))
                ModelState.AddModelError(nameof(donor.FullName), "Full name is required.");

            if (string.IsNullOrWhiteSpace(donor.BloodGroup))
                ModelState.AddModelError(nameof(donor.BloodGroup), "Blood group is required.");

            if (string.IsNullOrWhiteSpace(donor.ContactNo))
                ModelState.AddModelError(nameof(donor.ContactNo), "Contact number is required.");

            if (string.IsNullOrWhiteSpace(donor.City))
                ModelState.AddModelError(nameof(donor.City), "City is required.");

            if (!ModelState.IsValid)
            {
                return View(donor);
            }

            _context.Add(donor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Donor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FindAsync(id);
            if (donor == null) return NotFound();

            return View(donor);
        }

        // POST: /Donor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Donor donor)
        {
            if (id != donor.DonorId) return NotFound();

            // ---- Server-side validation only ----
            if (string.IsNullOrWhiteSpace(donor.FullName))
                ModelState.AddModelError(nameof(donor.FullName), "Full name is required.");

            if (string.IsNullOrWhiteSpace(donor.BloodGroup))
                ModelState.AddModelError(nameof(donor.BloodGroup), "Blood group is required.");

            if (string.IsNullOrWhiteSpace(donor.ContactNo))
                ModelState.AddModelError(nameof(donor.ContactNo), "Contact number is required.");

            if (string.IsNullOrWhiteSpace(donor.City))
                ModelState.AddModelError(nameof(donor.City), "City is required.");

            if (!ModelState.IsValid)
            {
                return View(donor);
            }

            try
            {
                _context.Update(donor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Donors.Any(e => e.DonorId == donor.DonorId))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Donor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FirstOrDefaultAsync(d => d.DonorId == id);
            if (donor == null) return NotFound();

            return View(donor);
        }

        // POST: /Donor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
