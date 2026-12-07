using System.Diagnostics;
using CampusEvents.Models;
using Microsoft.AspNetCore.Mvc;
namespace CampusEvents.Controllers;
public class HomeController : Controller
{
    [HttpGet] public IActionResult Index() => View();
    [HttpGet] public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Error()
{
	Response.StatusCode = StatusCodes.Status500InternalServerError;
	return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
}
