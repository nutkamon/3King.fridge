using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages;

// View-model สำหรับ Razor page (map จาก FridgeListing)
public class AuctionItem
{
    public int      Id           { get; set; }
    public string   Name         { get; set; } = "";
    public string   Brand        { get; set; } = "";
    public string   Type         { get; set; } = "";
    public string   Condition    { get; set; } = "";
    public string   ImageUrl     { get; set; } = "";
    public decimal  StartPrice   { get; set; }
    public decimal  CurrentPrice { get; set; }
    public decimal? BuyNowPrice  { get; set; }
    public int      BidCount     { get; set; }
    public DateTime EndAt        { get; set; }
    public string   Status       { get; set; } = "";
}

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<AuctionItem> Auctions { get; set; } = new();
    public string?           Filter   { get; set; }
    public string?           Sort     { get; set; }

    public async Task OnGetAsync(string? filter = null, string? sort = null)
    {
        Filter = filter;
        Sort   = sort;

        // ─── ดึงข้อมูลจาก SQLite ─────────────────────────────────
        var query = _db.FridgeListings.AsQueryable();

        if (filter is "active" or "ending" or "soon" or "ended")
            query = query.Where(f => f.Status == filter);

        query = sort switch
        {
            "price_asc"  => query.OrderBy(f => f.CurrentPrice),
            "price_desc" => query.OrderByDescending(f => f.CurrentPrice),
            "ending"     => query.OrderBy(f => f.EndAt),
            "newest"     => query.OrderByDescending(f => f.Id),
            _            => query.OrderBy(f => f.Id)
        };

        Auctions = await query
            .Select(f => new AuctionItem
            {
                Id           = f.Id,
                Name         = f.Name,
                Brand        = f.Brand,
                Type         = f.Type,
                Condition    = f.Condition,
                ImageUrl     = f.ImageUrl,
                StartPrice   = f.StartPrice,
                CurrentPrice = f.CurrentPrice,
                BuyNowPrice  = f.BuyNowPrice,
                BidCount     = f.BidCount,
                EndAt        = f.EndAt,
                Status       = f.Status,
            })
            .ToListAsync();
    }
}


