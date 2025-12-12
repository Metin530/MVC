using Microsoft.AspNetCore.Mvc;

namespace MVC_Project.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return Content("Login Page");
        }

        public IActionResult Register()
        {
            return Content("Register Page");
        }



    }
}