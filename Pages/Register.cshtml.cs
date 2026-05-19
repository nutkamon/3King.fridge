using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _3King.fridge.Models;

namespace _3King.fridge.Pages;

public class RegisterModel : PageModel
{
    private readonly UserManager<AppUser>   _users;
    private readonly SignInManager<AppUser> _signIn;

    public RegisterModel(UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        _users  = users;
        _signIn = signIn;
    }

    [BindProperty] public string DisplayName { get; set; } = "";
    [BindProperty] public string Email       { get; set; } = "";
    [BindProperty] public string Password    { get; set; } = "";
    [BindProperty] public string Confirm     { get; set; } = "";

    public string? ErrorMsg { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Password != Confirm)
        {
            ErrorMsg = "รหัสผ่านไม่ตรงกัน";
            return Page();
        }

        var user = new AppUser
        {
            UserName    = Email.Trim(),
            Email       = Email.Trim(),
            DisplayName = DisplayName.Trim()
        };

        var result = await _users.CreateAsync(user, Password);
        if (result.Succeeded)
        {
            await _signIn.SignInAsync(user, isPersistent: false);
            return RedirectToPage("/Index");
        }

        ErrorMsg = string.Join(", ", result.Errors.Select(e => e.Description));
        return Page();
    }
}
