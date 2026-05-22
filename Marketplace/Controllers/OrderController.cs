using Microsoft.AspNetCore.Mvc;
using Marketplace.Services;
using System.Linq;
using System.Diagnostics;

namespace Marketplace.Controllers
{
    public class OrderController : Controller
    {
        private readonly UserService _userService;

        public OrderController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public IActionResult Checkout([FromBody] CheckoutRequest request)
        {
            Debug.WriteLine("=== Checkout START ===");

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { success = false, message = "Не авторизован" });

            if (request?.Items == null || !request.Items.Any())
                return Json(new { success = false, message = "Корзина пуста" });

            var allProducts = _userService.GetAllProducts();

            foreach (var item in request.Items)
            {
                Debug.WriteLine($"Ищем товар: Id={item.ProductId}, Name={item.Name}");

                // Сначала ищем по ID
                var product = allProducts.FirstOrDefault(p => p.Id == item.ProductId);

                // Если не нашли по ID, ищем по имени
                if (product == null)
                {
                    product = allProducts.FirstOrDefault(p => p.Name == item.Name);
                    if (product != null)
                    {
                        Debug.WriteLine($"Товар найден по имени: {product.Name}, ID={product.Id}");
                    }
                }

                if (product == null)
                {
                    Debug.WriteLine($"ТОВАР НЕ НАЙДЕН! Id={item.ProductId}, Name={item.Name}");
                    return Json(new { success = false, message = $"Товар не найден: {item.Name}" });
                }

                if (product.Quantity >= item.Quantity)
                {
                    product.Quantity -= item.Quantity;
                    product.InStock = product.Quantity > 0;
                    _userService.UpdateProduct(product);
                    Debug.WriteLine($"Списано {item.Quantity} шт. Осталось: {product.Quantity}");
                }
                else
                {
                    return Json(new { success = false, message = $"Недостаточно товара: {product.Name} (в наличии: {product.Quantity})" });
                }
            }

            return Json(new { success = true, message = "Заказ оформлен" });
        }
    }

    public class CheckoutRequest
    {
        public List<CartItem> Items { get; set; }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}