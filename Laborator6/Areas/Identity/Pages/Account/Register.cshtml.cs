using System.ComponentModel.DataAnnotations;
using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MediiProgramareLab2.Areas.Identity.Pages.Account;
public class RegisterModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, ApplicationDbContext db) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public class InputModel
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password), Display(Name = "Parolă")] public string Password { get; set; } = "";
        [DataType(DataType.Password), Compare("Password"), Display(Name = "Confirmă parola")] public string ConfirmPassword { get; set; } = "";
    }
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid) return Page();
        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
        var result = await users.CreateAsync(user, Input.Password);
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError("", error.Description); return Page(); }
        await users.AddToRoleAsync(user, "User");
        db.Members.Add(new Member { Email = Input.Email });
        await db.SaveChangesAsync();
        await signIn.SignInAsync(user, false);
        return LocalRedirect(returnUrl ?? "/");
    }
}
