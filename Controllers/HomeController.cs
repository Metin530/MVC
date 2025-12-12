using Microsoft.AspNetCore.Mvc;
using MVC_Project.Models;
using MVC_Project.ViewModels;

namespace MVC_Project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product{ Name="Yehudi", Description="Flagship", Price=2500, DiscountPrice=2200, Color="Soap", Category="Human", Image="https://www.imagineonline.store/products/iphone-15-pro-mtuv3hn-a?srsltid=AfmBOoqbOh39_LzBmMkaW6LdtphI2iF2M0estuT5d-euK-lGJJlPX1ef"},
                new Product{ Name="Sony Black NN", Description="Android Flagship", Price=2400, DiscountPrice=2100, Color="Black", Category=" Work Phone", Image="https://smartelectronics.az/az/mehsullar/samsung-galaxy-s24-ultra--sm-s928--12gb-256gb-titanium-black"},
            };

            var vm = new HomeVM
            {
                Products = products
            };

            return View(vm);
        }

        public IActionResult Product()
        {
            return Content("Product Page");
        }

        public IActionResult Detail()
        {
            return Content("Detail Page");
        }



    }
}