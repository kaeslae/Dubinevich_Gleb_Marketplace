using Microsoft.AspNetCore.Mvc;
using Marketplace.Models;
using Marketplace.Services;

namespace Marketplace.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;

        public AccountController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            // Если пользователь уже вошёл, перенаправляем на главную
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Products");
            return View();
        }

        [HttpPost]
        public IActionResult Register(SimpleRegisterModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Password != model.ConfirmPassword)
                {
                    ModelState.AddModelError("", "Пароли не совпадают");
                    return View(model);
                }

                // Передаём все 5 параметров: fullName, email, password, city, phone
                var success = _userService.Register(model.FullName, model.Email, model.Password, model.City, model.Phone);
                if (success)
                {
                    var user = _userService.Login(model.Email, model.Password);
                    if (user != null)
                    {
                        HttpContext.Session.SetInt32("UserId", user.Id);
                        HttpContext.Session.SetString("UserFullName", user.FullName);
                        HttpContext.Session.SetString("UserEmail", user.Email);
                        HttpContext.Session.SetString("UserAvatar", user.Avatar);
                        return RedirectToAction("Index", "Products");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Пользователь с таким email уже существует");
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Products");
            return View();
        }

        [HttpPost]
        public IActionResult Login(SimpleLoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.Login(model.Email, model.Password);
                if (user != null)
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("UserFullName", user.FullName);
                    HttpContext.Session.SetString("UserEmail", user.Email);
                    HttpContext.Session.SetString("UserAvatar", user.Avatar);

                    if (model.RememberMe)
                    {
                        // Устанавливаем более долгое время сессии
                        HttpContext.Session.SetInt32("RememberMe", 1);
                    }

                    return RedirectToAction("Index", "Products");
                }
                else
                {
                    ModelState.AddModelError("", "Неверный email или пароль");
                }
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Products");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}