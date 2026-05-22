using Microsoft.AspNetCore.Mvc;
using Marketplace.Models;
using Marketplace.Services;

namespace Marketplace.Controllers
{
    public class MyProductsController : Controller
    {
        private readonly UserService _userService;

        public MyProductsController(UserService userService)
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

            var products = _userService.GetUserProducts(userId.Value);
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product model, IFormFile? productImage)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var user = _userService.GetUserById(userId.Value);
            if (user == null) return RedirectToAction("Login", "Account");

            string imagePath = null;
            if (productImage != null && productImage.Length > 0)
            {
                try
                {
                    // Создаём папку images в корне проекта (не в wwwroot)
                    var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(productImage.FileName);
                    var filePath = Path.Combine(imagesFolder, uniqueName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await productImage.CopyToAsync(stream);
                    }

                    imagePath = "/images/" + uniqueName;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Ошибка загрузки фото: " + ex.Message);
                    imagePath = null;
                }
            }

            var newProduct = new Product
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                Image = string.IsNullOrEmpty(model.Image) ? "📦" : model.Image,
                ImageUrl = imagePath,
                Images = new List<string> { imagePath ?? model.Image ?? "📦" },
                Seller = user.FullName,
                SellerEmail = user.Email,
                SellerId = userId.Value,
                City = user.City ?? "Не указан",
                SellerRating = 0,
                SellerReviews = 0,
                InStock = model.Quantity > 0,
                Quantity = model.Quantity,
                Category = model.Category,
                Condition = model.Condition,
                CreatedAt = DateTime.Now
            };

            _userService.AddProduct(newProduct);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var product = _userService.GetProductById(id);
            if (product != null && product.SellerId == userId)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl) && product.ImageUrl.StartsWith("/images/"))
                {
                    var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "images");
                    var fileName = product.ImageUrl.Replace("/images/", "");
                    var oldPath = Path.Combine(imagesFolder, fileName);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                _userService.DeleteProduct(id);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var product = _userService.GetProductById(id);
            if (product == null || product.SellerId != userId)
            {
                return RedirectToAction("Index");
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product model, IFormFile? productImage)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var existingProduct = _userService.GetProductById(model.Id);
            if (existingProduct == null || existingProduct.SellerId != userId)
                return RedirectToAction("Index");

            if (productImage != null && productImage.Length > 0)
            {
                try
                {
                    var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(productImage.FileName);
                    var filePath = Path.Combine(imagesFolder, uniqueName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await productImage.CopyToAsync(stream);
                    }

                    // Удаляем старую картинку, если она есть
                    if (!string.IsNullOrEmpty(existingProduct.ImageUrl) && existingProduct.ImageUrl.StartsWith("/images/"))
                    {
                        var oldFileName = existingProduct.ImageUrl.Replace("/images/", "");
                        var oldPath = Path.Combine(imagesFolder, oldFileName);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    existingProduct.ImageUrl = "/images/" + uniqueName;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Ошибка загрузки фото: " + ex.Message);
                }
            }

            existingProduct.Name = model.Name;
            existingProduct.Price = model.Price;
            existingProduct.Description = model.Description;
            existingProduct.Image = string.IsNullOrEmpty(model.Image) ? existingProduct.Image : model.Image;
            existingProduct.Quantity = model.Quantity;
            existingProduct.InStock = model.Quantity > 0;
            existingProduct.Category = model.Category;
            existingProduct.Condition = model.Condition;

            _userService.UpdateProduct(existingProduct);
            return RedirectToAction("Index");
        }
    }
}