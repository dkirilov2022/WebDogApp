using Microsoft.AspNetCore.Mvc;

namespace WebDogApp.Controllers;

public class DogController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}