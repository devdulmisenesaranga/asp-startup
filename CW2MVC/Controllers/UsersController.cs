using Microsoft.AspNetCore.Mvc;

namespace CW2MVC.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

         public IActionResult Register()
        {
            return View();

        }
    }
}
