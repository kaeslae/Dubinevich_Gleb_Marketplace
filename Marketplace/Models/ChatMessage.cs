namespace Marketplace.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
        public int SellerId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerEmail { get; set; }
        public int BuyerId { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsFromBuyer { get; set; }
        public bool IsRead { get; set; }
    }

    public class ChatConversation
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
        public int SellerId { get; set; }
        public string OtherPartyName { get; set; }  // Имя собеседника
        public string LastMessage { get; set; }
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public List<ChatMessage> Messages { get; set; }
    }
}