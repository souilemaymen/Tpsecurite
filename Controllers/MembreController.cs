using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace tpsecurite.Controllers;

[Authorize(Roles = "Membre")]
public class MembreController : Controller
{
    public IActionResult Index() => View();
}