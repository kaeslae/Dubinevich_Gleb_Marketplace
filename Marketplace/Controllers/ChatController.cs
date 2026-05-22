using Microsoft.AspNetCore.Mvc;
using Marketplace.Models;
using Marketplace.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.Controllers
{
    public class ChatController : Controller
    {
        private readonly UserService _userService;
        private static List<ChatMessage> messages = new List<ChatMessage>();
        private static int nextId = 1;

        public ChatController(UserService userService)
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

            var userDialogs = messages
                .Where(m => m.BuyerId == userId || m.SellerId == userId)
                .ToList();

            var conversations = userDialogs
                .GroupBy(m => new { m.ProductId, m.SellerId, m.SellerName, m.SellerEmail, m.ProductName, m.ProductImage })
                .Select(g => {
                    // Определяем имя собеседника
                    string otherPartyName;
                    if (userId == g.Key.SellerId)
                    {
                        // Если текущий пользователь - продавец, собеседник - покупатель
                        var buyer = g.FirstOrDefault(m => m.BuyerId != 0);
                        otherPartyName = buyer?.BuyerName ?? "Покупатель";
                    }
                    else
                    {
                        // Если текущий пользователь - покупатель, собеседник - продавец
                        otherPartyName = g.Key.SellerName;
                    }

                    return new ChatConversation
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.ProductName,
                        ProductImage = g.Key.ProductImage,
                        SellerName = g.Key.SellerName,
                        SellerEmail = g.Key.SellerEmail,
                        SellerId = g.Key.SellerId,
                        OtherPartyName = otherPartyName,
                        LastMessage = g.OrderByDescending(m => m.SentAt).First().Message,
                        LastMessageTime = g.Max(m => m.SentAt),
                        UnreadCount = g.Count(m => !m.IsRead && m.SellerId == userId && !m.IsFromBuyer),
                        Messages = g.OrderBy(m => m.SentAt).ToList()
                    };
                })
                .OrderByDescending(c => c.LastMessageTime)
                .ToList();

            return View(conversations);
        }

        [HttpPost]
        public IActionResult SendMessage([FromBody] SendMessageRequest request)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { success = false, message = "Не авторизован" });

            if (string.IsNullOrWhiteSpace(request.Message))
                return Json(new { success = false, message = "Сообщение не может быть пустым" });

            var currentUser = _userService.GetUserById(userId.Value);
            if (currentUser == null)
                return Json(new { success = false, message = "Пользователь не найден" });

            var product = _userService.GetProductById(request.ProductId);
            if (product == null)
                return Json(new { success = false, message = "Товар не найден" });

            var seller = _userService.GetUserByEmail(product.SellerEmail);
            if (seller == null)
                return Json(new { success = false, message = "Продавец не найден" });

            bool isFromBuyer = (currentUser.Email != seller.Email);

            int buyerId = isFromBuyer ? currentUser.Id : 0;
            string buyerName = isFromBuyer ? currentUser.FullName : "";
            string buyerEmail = isFromBuyer ? currentUser.Email : "";

            if (!isFromBuyer)
            {
                var existingMessage = messages.FirstOrDefault(m => m.ProductId == request.ProductId && m.SellerId == seller.Id);
                if (existingMessage != null)
                {
                    buyerId = existingMessage.BuyerId;
                    buyerName = existingMessage.BuyerName;
                    buyerEmail = existingMessage.BuyerEmail;
                }
                else
                {
                    return Json(new { success = false, message = "Нет диалога" });
                }
            }

            var newMessage = new ChatMessage
            {
                Id = nextId++,
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                ProductImage = request.ProductImage ?? "🛍️",
                SellerName = seller.FullName,
                SellerEmail = seller.Email,
                SellerId = seller.Id,
                BuyerName = buyerName,
                BuyerEmail = buyerEmail,
                BuyerId = buyerId,
                Message = request.Message,
                SentAt = DateTime.Now,
                IsFromBuyer = isFromBuyer,
                IsRead = false
            };

            messages.Add(newMessage);
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult GetMessages(int productId, string sellerEmail)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new List<object>());

            var conversationMessages = messages
                .Where(m => m.ProductId == productId && m.SellerEmail == sellerEmail)
                .OrderBy(m => m.SentAt)
                .ToList();

            foreach (var msg in conversationMessages)
            {
                if ((msg.SellerId == userId && !msg.IsFromBuyer) || (msg.BuyerId == userId && msg.IsFromBuyer))
                {
                    msg.IsRead = true;
                }
            }

            return Json(conversationMessages);
        }

        [HttpGet]
        public IActionResult GetUnreadCount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { count = 0 });

            var count = messages.Count(m => !m.IsRead && m.SellerId == userId && !m.IsFromBuyer);
            return Json(new { count });
        }
    }

    public class SendMessageRequest
    {
        public int ProductId { get; set; }
        public string SellerEmail { get; set; }
        public string SellerName { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Message { get; set; }
    }
}