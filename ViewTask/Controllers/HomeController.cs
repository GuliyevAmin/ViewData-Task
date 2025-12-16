using Microsoft.AspNetCore.Mvc;
using ViewTask.Models;

namespace ViewTask.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new()
            {
                new Product { Name = "Laptop" },
                new Product { Name = "Smartphone" },
                new Product { Name = "Tablet" }
            };

            ViewData["Products"] = products;
            return View(products);
        }


        public IActionResult TaskTwo()
        {
            bool isSuccess = true;

            ViewBag.IsSuccess = isSuccess;

            return View();
        }
    }
}
