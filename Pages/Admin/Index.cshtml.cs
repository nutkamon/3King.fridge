using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<FridgeListing> Listings      { get; set; } = new();
    public int                 TotalBids     { get; set; }
    public decimal             TotalRevenue  { get; set; }
    public int                 TotalUsers    { get; set; }

    // สำหรับ chart: สถานะ
    public int CntActive  { get; set; }
    public int CntEnding  { get; set; }
    public int CntSoon    { get; set; }
    public int CntEnded   { get; set; }

    public async Task OnGetAsync()
    {
        Listings     = await _db.FridgeListings.OrderByDescending(f => f.CreatedAt).ToListAsync();
        TotalBids    = await _db.BidRecords.CountAsync();
        TotalRevenue = Listings.Where(l => l.Status == "ended").Sum(l => l.CurrentPrice);
        TotalUsers   = await _db.Users.CountAsync();

        CntActive  = Listings.Count(x => x.Status == "active");
        CntEnding  = Listings.Count(x => x.Status == "ending");
        CntSoon    = Listings.Count(x => x.Status == "soon");
        CntEnded   = Listings.Count(x => x.Status == "ended");
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var item = await _db.FridgeListings.FindAsync(id);
        if (item is not null)
        {
            _db.FridgeListings.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int id, string newStatus)
    {
        var item = await _db.FridgeListings.FindAsync(id);
        if (item is not null)
        {
            item.Status = newStatus;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
