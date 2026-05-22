namespace Marketplace.Models
{
    public class SimpleUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string City { get; set; }
        public string Avatar { get; set; }
        public string Phone { get; set; }
        public DateTime RegisteredAt { get; set; }
        public List<Address> Addresses { get; set; } = new List<Address>();
        public List<int> FavoriteProductIds { get; set; } = new List<int>();
    }

    public class Address
    {
        public int Id { get; set; }
        public string Title { get; set; } // Например: "Дом", "Работа"
        public string FullAddress { get; set; }
        public string Entrance { get; set; }
        public string Floor { get; set; }
        public string Apartment { get; set; }
        public string Comment { get; set; }
        public bool IsDefault { get; set; }
    }

    public class SimpleLoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }

    public class SimpleRegisterModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
    }
}