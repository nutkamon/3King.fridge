using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Models;

namespace _3King.fridge.Pages;

public class LogoutModel : PageModel
{
    private readonly SignInManager<AppUser> _signIn;
    public LogoutModel(SignInManager<AppUser> signIn) => _signIn = signIn;

    public async Task<IActionResult> OnPostAsync()
    {
        await _signIn.SignOutAsync();
        return RedirectToPage("/Index");
    }

    public IActionResult OnGet() => RedirectToPage("/Index");
}
