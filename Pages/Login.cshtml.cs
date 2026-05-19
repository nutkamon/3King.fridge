using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Models;

namespace _3King.fridge.Pages;

public class LoginModel : PageModel
{
    private readonly SignInManager<AppUser> _signIn;
    public LoginModel(SignInManager<AppUser> signIn) => _signIn = signIn;

    [BindProperty] public string Email    { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public bool   Remember { get; set; }

    public string? ErrorMsg { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMsg = "กรุณากรอกอีเมลและรหัสผ่าน";
            return Page();
        }

        var result = await _signIn.PasswordSignInAsync(
            Email.Trim(), Password, Remember, lockoutOnFailure: false);

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? "/");

        ErrorMsg = "อีเมลหรือรหัสผ่านไม่ถูกต้อง";
        return Page();
    }
}
