using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages.Admin;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly AppDbContext        _db;
    private readonly IWebHostEnvironment _env;

    public EditModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    [BindProperty] public FridgeListing Item      { get; set; } = new();
    [BindProperty] public IFormFile?    ImageFile { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.FridgeListings.FindAsync(id);
        if (item is null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (ImageFile is { Length: > 0 })
        {
            var ext     = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (allowed.Contains(ext))
            {
                var fileName = $"fridge_{Guid.NewGuid():N}{ext}";
                var dir      = Path.Combine(_env.WebRootPath, "images", "fridges");
                Directory.CreateDirectory(dir);
                var savePath = Path.Combine(dir, fileName);
                await using var stream = System.IO.File.Create(savePath);
                await ImageFile.CopyToAsync(stream);
                Item.ImageUrl = $"/images/fridges/{fileName}";
            }
        }

        _db.FridgeListings.Update(Item);
        await _db.SaveChangesAsync();
        return RedirectToPage("/Admin/Index");
    }
}
