using Microsoft.AspNetCore.Mvc;



namespace Naukri.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() //nakri
        {
            return View();
        }
        public IActionResult Privacy() //register form
        {

            return View();
        }
        public IActionResult Product() //flipkart
        {
            return View();
        }

    }
}