using Microsoft.AspNetCore.Mvc;
using Marketplace.Services;

namespace Marketplace.Controllers
{
    public class ProductController : Controller
    {
        private readonly UserService _userService;

        public ProductController(UserService userService)
        {
            _userService = userService;
        }

        public IActionResult Details(int id)
        {
            var product = _userService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}