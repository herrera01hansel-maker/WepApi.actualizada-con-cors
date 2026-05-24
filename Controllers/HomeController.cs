using Microsoft.AspNetCore.Mvc;

namespace WebAPI.clothing_store.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
