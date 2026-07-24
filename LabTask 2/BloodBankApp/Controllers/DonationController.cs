using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankApp.Models;

namespace BloodBankApp.Controllers
{
    public class DonationController : Controller
    {
        private readonly BloodBankDBContext _context;

        public DonationController(BloodBankDBContext context)
        {
            _context = context;
        }

        // GET: /Donation
        public async Task<IActionResult> Index()
        {
            var donations = await _context.Donations.Include(d => d.Donor).ToListAsync();
            return View(donations);
        }

        // GET: /Donation/Create
        public IActionResult Create()
        {
            ViewBag.Donors = _context.Donors.ToList();
            return View();
        }

        // POST: /Donation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Donation donation)
        {
            // ---- Server-side validation only ----
            if (donation.DonorId <= 0)
                ModelState.AddModelError(nameof(donation.DonorId), "Please select a donor.");

            if (donation.VolumeMl <= 0 || donation.VolumeMl > 2000)
                ModelState.AddModelError(nameof(donation.VolumeMl), "Volume must be between 1 and 2000 mL.");

            if (!ModelState.IsValid)
            {
                ViewBag.Donors = _context.Donors.ToList();
                return View(donation);
            }

            _context.Add(donation);
            await _context.SaveChangesAsync();

            // Keep Donor.LastDonationDate in sync
            var donor = await _context.Donors.FindAsync(donation.DonorId);
            if (donor != null && (donor.LastDonationDate == null || donation.DonationDate > donor.LastDonationDate))
            {
                donor.LastDonationDate = donation.DonationDate;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Donation/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donation = await _context.Donations.Include(d => d.Donor).FirstOrDefaultAsync(d => d.DonationId == id);
            if (donation == null) return NotFound();

            return View(donation);
        }

        // POST: /Donation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation != null)
            {
                _context.Donations.Remove(donation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
