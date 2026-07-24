using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankApp.Models;

namespace BloodBankApp.Controllers
{
    // View-model used only for the "donor + donation count" report
    public class DonorDonationCount
    {
        public int DonorId { get; set; }
        public string FullName { get; set; }
        public string BloodGroup { get; set; }
        public int TotalDonations { get; set; }
    }

    public class ReportsController : Controller
    {
        private readonly BloodBankDBContext _context;

        public ReportsController(BloodBankDBContext context)
        {
            _context = context;
        }

        // Feature 1: Filter donors by a selected blood group
        // GET: /Reports/FilterByBloodGroup?bloodGroup=A+
        public async Task<IActionResult> FilterByBloodGroup(string bloodGroup)
        {
            var donorsQuery = _context.Donors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(bloodGroup))
            {
                donorsQuery = donorsQuery.Where(d => d.BloodGroup == bloodGroup);
            }

            var donors = await donorsQuery.ToListAsync();

            ViewBag.SelectedBloodGroup = bloodGroup;
            ViewBag.BloodGroups = new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

            return View(donors);
        }

        // Feature 2: List all donors sorted by LastDonationDate, most recent first
        // GET: /Reports/SortedByLastDonation
        public async Task<IActionResult> SortedByLastDonation()
        {
            var donors = await _context.Donors
                .OrderByDescending(d => d.LastDonationDate)
                .ToListAsync();

            return View(donors);
        }

        // Feature 3: Show each donor alongside their total number of donations
        // GET: /Reports/DonationCounts
        public async Task<IActionResult> DonationCounts()
        {
            var result = await _context.Donors
                .Select(d => new DonorDonationCount
                {
                    DonorId = d.DonorId,
                    FullName = d.FullName,
                    BloodGroup = d.BloodGroup,
                    TotalDonations = d.Donations.Count()
                })
                .ToListAsync();

            return View(result);
        }

        // Feature 4: Display the total volume of blood (in mL) collected across all donations
        // GET: /Reports/TotalVolume
        public async Task<IActionResult> TotalVolume()
        {
            int totalVolume = await _context.Donations.SumAsync(d => (int?)d.VolumeMl) ?? 0;
            int totalDonations = await _context.Donations.CountAsync();

            ViewBag.TotalDonations = totalDonations;

            return View(totalVolume);
        }
    }
}
