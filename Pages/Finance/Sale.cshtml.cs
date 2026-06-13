using _3King.fridge.Data;
using _3King.fridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _3King.fridge.Pages.Finance;

public class SaleModel : PageModel
{
    private readonly AppDbContext _db;
    public SaleModel(AppDbContext db) => _db = db;

    [BindProperty] public SaleOrder          Order { get; set; } = new();
    [BindProperty] public List<SaleItemInput> Items { get; set; } = [];

    public class SaleItemInput
    {
        public string  Description { get; set; } = "";
        public decimal Quantity    { get; set; } = 1;
        public string  Unit        { get; set; } = "เครื่อง";
        public decimal UnitPrice   { get; set; }
    }

    // Product options from FridgeListings
    public List<(int Id, string Label, decimal Price)> ProductOptions { get; set; } = [];

    private async Task LoadProductOptionsAsync()
    {
        ProductOptions = await _db.FridgeListings
            .OrderBy(f => f.Name)
            .Select(f => new { f.Id, f.Name, f.Brand, f.CurrentPrice })
            .ToListAsync()
            .ContinueWith(t => t.Result
                .Select(f => (f.Id, $"{f.Name}{(string.IsNullOrEmpty(f.Brand) ? "" : " — " + f.Brand)}", f.CurrentPrice))
                .ToList());
    }

    public async Task OnGetAsync()
    {
        Order.Date        = DateTime.Today;
        Order.OrderNumber = await GenerateOrderNumberAsync();
        await LoadProductOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Order.Items");
        ModelState.Remove("Order.OrderNumber");

        if (!ModelState.IsValid) { await LoadProductOptionsAsync(); return Page(); }

        var validItems = Items.Where(i => !string.IsNullOrWhiteSpace(i.Description)).ToList();
        if (!validItems.Any())
        {
            ModelState.AddModelError("", "กรุณาเพิ่มรายการอย่างน้อย 1 รายการ");
            await LoadProductOptionsAsync();
            return Page();
        }

        Order.OrderNumber = await GenerateOrderNumberAsync();
        Order.Items = validItems.Select(i => new SaleOrderItem
        {
            Description = i.Description,
            Quantity    = i.Quantity,
            Unit        = i.Unit,
            UnitPrice   = i.UnitPrice,
            Amount      = i.Quantity * i.UnitPrice
        }).ToList();

        Order.ItemsTotal = Order.Items.Sum(i => i.Amount);
        Order.GrandTotal = Order.ItemsTotal + Order.DeliveryFee;
        Order.CreatedAt  = DateTime.Now;

        _db.SaleOrders.Add(Order);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"บันทึกใบเสร็จ {Order.OrderNumber} เรียบร้อย ยอดรวม {Order.GrandTotal:#,##0.00} ฿";
        return RedirectToPage("Index", new { Year = Order.Date.Year, Month = Order.Date.Month });
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        string prefix = $"3K-{DateTime.Now:yyyyMMdd}-";
        int count = await _db.SaleOrders.CountAsync(s => s.OrderNumber.StartsWith(prefix));
        return $"{prefix}{(count + 1):D3}";
    }
}
