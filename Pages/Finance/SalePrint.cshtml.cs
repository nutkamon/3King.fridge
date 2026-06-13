using _3King.fridge.Data;
using _3King.fridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _3King.fridge.Pages.Finance;

public class SalePrintModel : PageModel
{
    private readonly AppDbContext _db;
    public SalePrintModel(AppDbContext db) => _db = db;

    public SaleOrder Order { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var order = await _db.SaleOrders
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (order == null) return NotFound();

        Order = order;
        return Page();
    }
}
