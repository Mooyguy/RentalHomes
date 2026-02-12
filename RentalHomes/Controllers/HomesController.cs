using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalHomes.Data;
using RentalHomes.Models;
using System.Security.Claims;

namespace RentalHomes.Controllers;

public class HomesController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: Homes
    public async Task<IActionResult> Index()
    {
        var homes = await context.Homes.Include(h => h.Owner).ToListAsync();
        return View(homes);
    }

    // GET: Homes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var home = await context.Homes
            .Include(h => h.Owner)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (home == null) return NotFound();

        return View(home);
    }

    // GET: Homes/Panel
    [Authorize]
    public async Task<IActionResult> Panel()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var homes = await context.Homes
            .Where(h => h.OwnerId == userId)
            .ToListAsync();
        
        // Also get inquiries for these homes
        var inquiries = await context.Inquiries
            .Include(i => i.Home)
            .Where(i => i.Home!.OwnerId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        ViewBag.Inquiries = inquiries;
        return View(homes);
    }

    // GET: Homes/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Homes/Create
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Address,Price,ImageUrl")] Home home)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Challenge();

        home.OwnerId = userId;
        
        // Remove validation for OwnerId if it was somehow added, though ValidateNever should handle it
        ModelState.Remove("OwnerId");

        if (ModelState.IsValid)
        {
            context.Add(home);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Panel));
        }
        return View(home);
    }

    // GET: Homes/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var home = await context.Homes.FindAsync(id);
        
        if (home == null || home.OwnerId != userId) return NotFound();
        
        return View(home);
    }

    // POST: Homes/Edit/5
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Address,Price,ImageUrl")] Home home)
    {
        if (id != home.Id) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var existingHome = await context.Homes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        
        if (existingHome == null || existingHome.OwnerId != userId) return NotFound();

        home.OwnerId = userId;
        ModelState.Remove("OwnerId");

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(home);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HomeExists(home.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Panel));
        }
        return View(home);
    }

    // GET: Homes/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var home = await context.Homes
            .Include(h => h.Owner)
            .FirstOrDefaultAsync(m => m.Id == id);
            
        if (home == null || home.OwnerId != userId) return NotFound();

        return View(home);
    }

    // POST: Homes/Delete/5
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var home = await context.Homes.FindAsync(id);
        
        if (home != null && home.OwnerId == userId)
        {
            context.Homes.Remove(home);
            await context.SaveChangesAsync();
        }
        
        return RedirectToAction(nameof(Panel));
    }

    // POST: Homes/Inquire
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inquire([Bind("HomeId,RequesterName,RequesterEmail,Message")] Inquiry inquiry)
    {
        ModelState.Remove("Home");
        if (ModelState.IsValid)
        {
            inquiry.CreatedAt = DateTime.UtcNow;
            context.Add(inquiry);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Your inquiry has been sent successfully!";
            return RedirectToAction(nameof(Details), new { id = inquiry.HomeId });
        }
        
        var home = await context.Homes.Include(h => h.Owner).FirstOrDefaultAsync(m => m.Id == inquiry.HomeId);
        return View("Details", home);
    }

    private bool HomeExists(int id)
    {
        return context.Homes.Any(e => e.Id == id);
    }
}