using Microsoft.AspNetCore.Mvc;
namespace api_visual_development.Controllers;
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
