using Marketplace.Models;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

namespace Marketplace.Services
{
    public class UserService
    {
        private readonly string _usersFilePath;
        private readonly string _productsFilePath;
        private List<SimpleUser> _users;
        private List<Product> _products;

        public UserService()
        {
            _usersFilePath = Path.Combine(Directory.GetCurrentDirectory(), "users.json");
            _productsFilePath = Path.Combine(Directory.GetCurrentDirectory(), "products.json");
            LoadUsers();
            LoadProducts();
            FixAllProductsEmail();
        }

        private void LoadUsers()
        {
            if (File.Exists(_usersFilePath))
            {
                var json = File.ReadAllText(_usersFilePath);
                _users = JsonSerializer.Deserialize<List<SimpleUser>>(json) ?? new List<SimpleUser>();
            }
            else
            {
                _users = new List<SimpleUser>();
                _users.Add(new SimpleUser
                {
                    Id = 1,
                    FullName = "Тестовый пользователь",
                    Email = "test@test.com",
                    PasswordHash = HashPassword("123456"),
                    City = "Москва",
                    Avatar = "👤",
                    Phone = "+7 (999) 123-45-67",
                    RegisteredAt = DateTime.Now,
                    Addresses = new List<Address>(),
                    FavoriteProductIds = new List<int>()
                });
                SaveUsers();
            }
        }

        private void SaveUsers()
        {
            var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_usersFilePath, json);
        }

        private void LoadProducts()
        {
            if (File.Exists(_productsFilePath))
            {
                var json = File.ReadAllText(_productsFilePath);
                _products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();

                // <-- ДОБАВЛЕНО: если у товара нет количества, ставим 10 штук
                foreach (var product in _products)
                {
                    if (product.Quantity == 0)
                    {
                        product.Quantity = 10;
                    }
                    product.InStock = product.Quantity > 0;
                }
                SaveProducts();
            }
            else
            {
                _products = new List<Product>();
                SaveProducts();
            }
        }

        private void SaveProducts()
        {
            var json = JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_productsFilePath, json);
        }

        public void FixAllProductsEmail()
        {
            foreach (var product in _products)
            {
                if (string.IsNullOrEmpty(product.SellerEmail))
                {
                    var seller = _users.FirstOrDefault(u => u.FullName == product.Seller);
                    if (seller != null)
                    {
                        product.SellerEmail = seller.Email;
                        product.SellerId = seller.Id;
                    }
                    else
                    {
                        var firstUser = _users.FirstOrDefault();
                        if (firstUser != null)
                        {
                            product.SellerEmail = firstUser.Email;
                            product.SellerId = firstUser.Id;
                        }
                        else
                        {
                            product.SellerEmail = "test@test.com";
                            product.SellerId = 1;
                        }
                    }
                }

                if (product.SellerId == 0)
                {
                    var seller = _users.FirstOrDefault(u => u.Email == product.SellerEmail);
                    if (seller != null)
                    {
                        product.SellerId = seller.Id;
                    }
                }
            }
            SaveProducts();
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public bool Register(string fullName, string email, string password, string city, string phone)
        {
            if (_users.Any(u => u.Email.ToLower() == email.ToLower()))
                return false;

            var newUser = new SimpleUser
            {
                Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1,
                FullName = fullName,
                Email = email,
                PasswordHash = HashPassword(password),
                City = city,
                Phone = phone,
                Avatar = "👤",
                RegisteredAt = DateTime.Now,
                Addresses = new List<Address>(),
                FavoriteProductIds = new List<int>()
            };

            _users.Add(newUser);
            SaveUsers();
            return true;
        }

        public SimpleUser Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            if (user == null)
                return null;

            var hash = HashPassword(password);
            if (user.PasswordHash == hash)
                return user;

            return null;
        }

        public SimpleUser GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public SimpleUser GetUserByEmail(string email)
        {
            return _users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
        }

        public List<SimpleUser> GetAllUsers()
        {
            return _users;
        }

        public void UpdateUser(SimpleUser user)
        {
            var index = _users.FindIndex(u => u.Id == user.Id);
            if (index != -1)
            {
                _users[index] = user;
                SaveUsers();
            }
        }

        public void UpdateProduct(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index != -1)
            {
                _products[index] = product;
                SaveProducts();  // сохраняем в файл
            }
        }

        // Адреса
        public void AddAddress(int userId, Address address)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                address.Id = user.Addresses.Count > 0 ? user.Addresses.Max(a => a.Id) + 1 : 1;
                user.Addresses.Add(address);
                UpdateUser(user);
            }
        }

        public void RemoveAddress(int userId, int addressId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                var address = user.Addresses.FirstOrDefault(a => a.Id == addressId);
                if (address != null)
                {
                    user.Addresses.Remove(address);
                    UpdateUser(user);
                }
            }
        }

        public void SetDefaultAddress(int userId, int addressId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                foreach (var addr in user.Addresses)
                {
                    addr.IsDefault = (addr.Id == addressId);
                }
                UpdateUser(user);
            }
        }

        // Избранное
        public void AddToFavorites(int userId, int productId)
        {
            var user = GetUserById(userId);
            if (user != null && !user.FavoriteProductIds.Contains(productId))
            {
                user.FavoriteProductIds.Add(productId);
                UpdateUser(user);
            }
        }

        public void RemoveFromFavorites(int userId, int productId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.FavoriteProductIds.Remove(productId);
                UpdateUser(user);
            }
        }

        public bool IsFavorite(int userId, int productId)
        {
            var user = GetUserById(userId);
            return user != null && user.FavoriteProductIds.Contains(productId);
        }

        public List<int> GetFavorites(int userId)
        {
            var user = GetUserById(userId);
            return user?.FavoriteProductIds ?? new List<int>();
        }

        // Товары
        public List<Product> GetAllProducts()
        {
            return _products.OrderByDescending(p => p.CreatedAt).ToList();
        }

        public List<Product> GetUserProducts(int userId)
        {
            return _products.Where(p => p.SellerId == userId).OrderByDescending(p => p.CreatedAt).ToList();
        }

        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void AddProduct(Product product)
        {
            product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            product.CreatedAt = DateTime.Now;
            product.InStock = product.Quantity > 0; // <-- ДОБАВЛЕНО
            _products.Add(product);
            SaveProducts();
        }

        public void DeleteProduct(int productId)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                _products.Remove(product);
                SaveProducts();
            }
        }
    }
}