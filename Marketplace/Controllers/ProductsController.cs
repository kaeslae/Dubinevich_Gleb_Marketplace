using Microsoft.AspNetCore.Mvc;
using Marketplace.Services;
using System.Linq;

namespace Marketplace.Controllers
{
    public class ProductsController : Controller
    {
        private readonly UserService _userService;

        public ProductsController(UserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            var products = _userService.GetAllProducts();
            return View(products);
        }

        [HttpGet]
        public IActionResult GetFavorites()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new System.Collections.Generic.List<object>());

            var favoriteIds = _userService.GetFavorites(userId.Value);
            var allProducts = _userService.GetAllProducts();
            var favoriteProducts = allProducts.Where(p => favoriteIds.Contains(p.Id)).Select(p => new {
                p.Id,
                p.Name,
                p.Price,
                p.Image,
                p.Description
            }).ToList();

            return Json(favoriteProducts);
        }

        [HttpGet]
        public IActionResult IsFavorite(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { isFavorite = false });

            var isFavorite = _userService.IsFavorite(userId.Value, productId);
            return Json(new { isFavorite = isFavorite });
        }
    }
}