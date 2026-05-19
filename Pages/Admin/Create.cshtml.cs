using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Data;
using _3King.fridge.Models;

namespace _3King.fridge.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly AppDbContext        _db;
    private readonly IWebHostEnvironment _env;

    public CreateModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    [BindProperty] public FridgeListing Item      { get; set; } = new();
    [BindProperty] public IFormFile?    ImageFile { get; set; }

    public void OnGet() { }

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

        Item.CreatedAt = DateTime.Now;
        _db.FridgeListings.Add(Item);
        await _db.SaveChangesAsync();
        return RedirectToPage("/Admin/Index");
    }
}
