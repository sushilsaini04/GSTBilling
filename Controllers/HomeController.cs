using Microsoft.AspNetCore.Mvc;

namespace GSTBilling.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
