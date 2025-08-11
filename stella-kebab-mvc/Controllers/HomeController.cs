using Microsoft.AspNetCore.Mvc;

namespace StellaKebab.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // ممكن هنا نعرض منيو مختصرة أو عروض
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "مطعم Stella Kebab - أفضل مشويات وأكلات شرقية في روما.";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Phone"] = "+39 123 456 789";
            ViewData["Address"] = "Via Roma 123, Rome, Italy";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
