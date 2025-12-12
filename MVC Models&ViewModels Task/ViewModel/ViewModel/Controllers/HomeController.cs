using Microsoft.AspNetCore.Mvc;
using ViewModel.Models;
using ViewModel.ViewModels;

namespace ViewModel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Product product = new Product()
            {
                Name = "Test",
                Description = "Test",
                Price = 100
            };
            HomeVM vm = new HomeVM()
            {
                Product = product
            };
            return View(vm);
        }
        public IActionResult Product()
        {
            return View();
        }
        public IActionResult Detail()
        {
            return View();
        }
    }
}
