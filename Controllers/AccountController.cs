using tpsecurite.Data;
using tpsecurite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace tpsecurite.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Compte temporairement verrouillé. Réessayez dans quelques minutes.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            return View(model);
        }

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
            return StatusCode(StatusCodes.Status403Forbidden);

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains(RoleInitializer.Admin)) return Redirect("/Admin");
        if (roles.Contains(RoleInitializer.Bibliothecaire)) return Redirect("/Bibliothecaire");
        if (roles.Contains(RoleInitializer.Membre)) return Redirect("/Membre");
        if (roles.Contains(RoleInitializer.Lecteur)) return Redirect("/Lecteur");

        await _signInManager.SignOutAsync();
        return StatusCode(StatusCodes.Status403Forbidden);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}