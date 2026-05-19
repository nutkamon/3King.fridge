using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty] public FridgeListing Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Item.CreatedAt = DateTime.Now;
        _db.FridgeListings.Add(Item);
        await _db.SaveChangesAsync();
        return RedirectToPage("/Admin/Index");
    }
}
