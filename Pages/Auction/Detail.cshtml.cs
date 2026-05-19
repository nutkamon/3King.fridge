using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages.Auction;

public class DetailModel : PageModel
{
    private readonly AppDbContext          _db;
    private readonly UserManager<AppUser>  _userManager;

    public DetailModel(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db          = db;
        _userManager = userManager;
    }

    public FridgeListing?  Listing  { get; set; }
    public List<BidRecord> BidHistory { get; set; } = new();

    [TempData] public string? SuccessMessage { get; set; }
    [TempData] public string? ErrorMessage   { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Listing = await _db.FridgeListings
            .FirstOrDefaultAsync(f => f.Id == id);

        if (Listing is null) return NotFound();

        BidHistory = await _db.BidRecords
            .Where(b => b.ListingId == id)
            .OrderByDescending(b => b.PlacedAt)
            .Take(20)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostBidAsync(int id, decimal amount)
    {
        // ต้องเข้าสู่ระบบก่อนบิด
        if (!User.Identity!.IsAuthenticated)
            return RedirectToPage("/Login", new { returnUrl = $"/Auction/{id}" });

        var listing = await _db.FridgeListings.FindAsync(id);
        if (listing is null) return NotFound();

        if (listing.Status == "ended" || listing.Status == "soon")
        {
            ErrorMessage = "ไม่สามารถบิดได้ในขณะนี้";
            return RedirectToPage(new { id });
        }

        var minBid = listing.CurrentPrice + listing.MinIncrement;
        if (amount < minBid)
        {
            ErrorMessage = $"ราคาต้องไม่ต่ำกว่า ฿{minBid:N0}";
            return RedirectToPage(new { id });
        }

        var currentUser = await _userManager.GetUserAsync(User);
        var bidderName  = currentUser?.DisplayName ?? User.Identity?.Name ?? "ผู้ใช้ไม่ระบุชื่อ";

        // อัปเดตราคาปัจจุบัน
        listing.CurrentPrice = amount;
        listing.BidCount++;

        // ล้าง winning เก่า
        var prevWinning = await _db.BidRecords
            .Where(b => b.ListingId == id && b.IsWinning)
            .ToListAsync();
        prevWinning.ForEach(b => b.IsWinning = false);

        // เพิ่ม bid ใหม่
        _db.BidRecords.Add(new BidRecord
        {
            ListingId  = id,
            BidderName = bidderName,
            UserId     = currentUser?.Id,
            Amount     = amount,
            PlacedAt   = DateTime.Now,
            IsWinning  = true
        });

        await _db.SaveChangesAsync();
        SuccessMessage = $"บิด ฿{amount:N0} สำเร็จ!";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostBuyNowAsync(int id)
    {
        // ต้องเข้าสู่ระบบก่อนซื้อ
        if (!User.Identity!.IsAuthenticated)
            return RedirectToPage("/Login", new { returnUrl = $"/Auction/{id}" });

        var listing = await _db.FridgeListings.FindAsync(id);
        if (listing is null || !listing.BuyNowPrice.HasValue) return NotFound();

        if (listing.Status == "ended")
        {
            ErrorMessage = "การประมูลปิดแล้ว";
            return RedirectToPage(new { id });
        }

        var currentUser = await _userManager.GetUserAsync(User);
        var bidderName  = currentUser?.DisplayName ?? User.Identity?.Name ?? "ผู้ใช้ไม่ระบุชื่อ";

        listing.CurrentPrice = listing.BuyNowPrice.Value;
        listing.Status       = "ended";
        listing.BidCount++;

        _db.BidRecords.Add(new BidRecord
        {
            ListingId  = id,
            BidderName = bidderName,
            UserId     = currentUser?.Id,
            Amount     = listing.BuyNowPrice.Value,
            PlacedAt   = DateTime.Now,
            IsWinning  = true
        });

        await _db.SaveChangesAsync();
        SuccessMessage = $"ซื้อทันที ฿{listing.BuyNowPrice.Value:N0} สำเร็จ!";
        return RedirectToPage(new { id });
    }
}
