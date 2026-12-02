using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace tpsecurite.Controllers;

[Authorize(Roles = "Lecteur")]
public class LecteurController : Controller
{
    public IActionResult Index() => View();
}