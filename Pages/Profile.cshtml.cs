using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly AppDbContext         _db;
    private readonly UserManager<AppUser> _userManager;

    public ProfileModel(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db          = db;
        _userManager = userManager;
    }

    public AppUser?                         AppUser    { get; set; }
    public List<BidWithListing>             MyBids     { get; set; } = new();
    public int                              WinCount   { get; set; }
    public decimal                          TotalSpent { get; set; }

    public class BidWithListing
    {
        public BidRecord     Bid     { get; set; } = null!;
        public FridgeListing Listing { get; set; } = null!;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        AppUser = await _userManager.GetUserAsync(User);
        if (AppUser is null) return RedirectToPage("/Login");

        var bids = await _db.BidRecords
            .Where(b => b.UserId == AppUser.Id)
            .Include(b => b.Listing)
            .OrderByDescending(b => b.PlacedAt)
            .ToListAsync();

        MyBids = bids
            .Where(b => b.Listing is not null)
            .Select(b => new BidWithListing { Bid = b, Listing = b.Listing! })
            .ToList();

        WinCount   = MyBids.Count(x => x.Bid.IsWinning);
        TotalSpent = MyBids.Where(x => x.Bid.IsWinning && x.Listing.Status == "ended")
                           .Sum(x => x.Bid.Amount);

        return Page();
    }
}
