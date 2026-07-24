using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankManagement.Models;

public class DonationsController : Controller
{
    private readonly BloodBankDbContext _context;

    public DonationsController(BloodBankDbContext context)
    {
        _context = context;
    }

    // GET: Donations
    public async Task<IActionResult> Index()
    {
        return View(await _context.Donations.ToListAsync());
    }

    // GET: Donations/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var donation = await _context.Donations
            .FirstOrDefaultAsync(m => m.DonationId == id);

        if (donation == null)
        {
            return NotFound();
        }

        return View(donation);
    }

    // GET: Donations/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Donations/Create
    [HttpPost]
    public async Task<IActionResult> Create([Bind("DonationId,DonorId,DonationDate,VolumeMl,CampName")] Donation donation)
    {
        ModelState.Remove("Donor");

        if (ModelState.IsValid)
        {
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(donation);
    }

    // GET: Donations/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var donation = await _context.Donations.FindAsync(id);

        if (donation == null)
        {
            return NotFound();
        }

        return View(donation);
    }

    // POST: Donations/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("DonationId,DonorId,DonationDate,VolumeMl,CampName")] Donation donation)
    {
        ModelState.Remove("Donor");

        if (id != donation.DonationId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(donation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonationExists(donation.DonationId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(donation);
    }

    // GET: Donations/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var donation = await _context.Donations
            .FirstOrDefaultAsync(m => m.DonationId == id);

        if (donation == null)
        {
            return NotFound();
        }

        return View(donation);
    }

    // POST: Donations/Delete/5
    [HttpPost, ActionName("Delete")]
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

    private bool DonationExists(int id)
    {
        return _context.Donations.Any(e => e.DonationId == id);
    }
}