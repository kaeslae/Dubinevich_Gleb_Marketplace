using Microsoft.AspNetCore.Mvc;
using Marketplace.Services;
using Marketplace.Models;

namespace Marketplace.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserService _userService;

        public ProfileController(UserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _userService.GetUserById(userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateProfile(string fullName, string phone, string city)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = _userService.GetUserById(userId.Value);
            if (user != null)
            {
                user.FullName = fullName;
                user.Phone = phone;
                user.City = city;
                _userService.UpdateUser(user);

                HttpContext.Session.SetString("UserFullName", user.FullName);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddAddress(string title, string fullAddress, string entrance, string floor, string apartment, string comment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var newAddress = new Address
            {
                Title = title,
                FullAddress = fullAddress,
                Entrance = entrance,
                Floor = floor,
                Apartment = apartment,
                Comment = comment,
                IsDefault = false
            };

            _userService.AddAddress(userId.Value, newAddress);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveAddress(int addressId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            _userService.RemoveAddress(userId.Value, addressId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SetDefaultAddress(int addressId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            _userService.SetDefaultAddress(userId.Value, addressId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleFavorite([FromBody] ToggleFavoriteRequest request)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { success = false, message = "Не авторизован", isFavorite = false });

            if (_userService.IsFavorite(userId.Value, request.ProductId))
            {
                _userService.RemoveFromFavorites(userId.Value, request.ProductId);
                return Json(new { success = true, isFavorite = false });
            }
            else
            {
                _userService.AddToFavorites(userId.Value, request.ProductId);
                return Json(new { success = true, isFavorite = true });
            }
        }
    }

    public class ToggleFavoriteRequest
    {
        public int ProductId { get; set; }
    }
}