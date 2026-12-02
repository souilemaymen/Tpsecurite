using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace tpsecurite.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(UserManager<IdentityUser> userManager) => _userManager = userManager;

    public async Task<IActionResult> Index()
    {
        var comptes = new List<(string Email, string Roles)>();
        foreach (var user in _userManager.Users.OrderBy(u => u.Email).ToList())
        {
            var roles = await _userManager.GetRolesAsync(user);
            comptes.Add((user.Email ?? user.UserName ?? "?", string.Join(", ", roles)));
        }
        return View(comptes);
    }
}