using LiquorShopTemplate.Models;
using Microsoft.AspNetCore.Mvc;

namespace LiquorShopTemplate.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>
{
             new Product { Id = 1, Name = "Coca-Cola", Price = 1.50m, ImageURL = "image_2.jpg" },
             new Product { Id = 2, Name = "Pepsi", Price = 1.40m, ImageURL = "kind-2.jpg" },
             new Product { Id = 3, Name = "Fanta Orange", Price = 1.30m, ImageURL = "kind-4.jpg" },
             new Product { Id = 4, Name = "Red Bull Energy Drink", Price = 2.80m, ImageURL = "kind-6.jpg" },
             new Product { Id = 5, Name = "Heineken Beer", Price = 3.20m, ImageURL = "prod-10.jpg" },
             new Product { Id = 6, Name = "Sprite", Price = 3.50m, ImageURL = "image_6.jpg" },
             new Product { Id = 7, Name = "Jack Daniel's Whiskey", Price = 15.00m, ImageURL = "prod-12.jpg" },
             new Product { Id = 8, Name = "Vodka", Price = 12.00m, ImageURL = "image_5.jpg" }
};


            return View(products);
        }
    }
}
