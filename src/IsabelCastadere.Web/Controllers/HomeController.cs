using Microsoft.AspNetCore.Mvc;
namespace IsabelCastadere.Web.Controllers;
public sealed class HomeController : Controller { public IActionResult Index() => View(); public IActionResult Error() => View(); }