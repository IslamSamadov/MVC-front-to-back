using Microsoft.AspNetCore.Mvc;

namespace ProniaApp.Controllers
{
    public class Error404Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
