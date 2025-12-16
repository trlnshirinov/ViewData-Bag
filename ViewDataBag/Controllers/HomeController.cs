using Microsoft.AspNetCore.Mvc;
using ViewDataBag.Models;
using ViewDataBag.ViewModels;

namespace ViewDataBag.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            List<ProductName> products = new List<ProductName>()
            {
                new ProductName() { ProductNames = "Laptop" },
                new ProductName() { ProductNames = "Smartphone" },
                new ProductName() { ProductNames = "Tablet" },
                new ProductName() { ProductNames = "Monitor" },
                new ProductName() { ProductNames = "Keyboard" }
            };

            ViewData["Products"] = products; ;


            return View();
        }

        public IActionResult Task2()
        {
            bool IsSuccess = false;

            ViewBag.IsSuccess = IsSuccess;

            return View();
        }
    }
}
