using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sigca.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
