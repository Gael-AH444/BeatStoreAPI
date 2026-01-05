using Microsoft.AspNetCore.Mvc;

namespace BeatStoreAPI.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
