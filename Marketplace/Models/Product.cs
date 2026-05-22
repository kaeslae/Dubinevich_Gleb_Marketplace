namespace Marketplace.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string ImageUrl { get; set; }  // <-- ДОБАВЛЕНО
        public List<string> Images { get; set; }
        public string Seller { get; set; }
        public string SellerEmail { get; set; }
        public int SellerId { get; set; }
        public string City { get; set; }
        public double SellerRating { get; set; }
        public int SellerReviews { get; set; }
        public bool InStock { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Category { get; set; }
        public string Condition { get; set; }
    }
}