using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб_4
{
    public interface ISearchable
    {
        List<Product> SearchByPrice(double maxPrice);
        List<Product> SearchByCategory(string category);
        List<Product> SearchByRating(double minRating);
    }

    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public double Rating { get; set; }

        public Product(string name, double price, string desc, string cat, double rating)
        {
            Name = name;
            Price = price;
            Description = desc;
            Category = cat;
            Rating = rating;
        }

        public override string ToString() => $"{Name} ({Category}) - {Price} грн. [★ {Rating}]";
    }

    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public List<Order> PurchaseHistory { get; set; }

        public User(string login, string password)
        {
            Login = login;
            Password = password;
            PurchaseHistory = new List<Order>();
        }
    }

    public class Order
    {
        public List<Product> Items { get; set; }
        public string Status { get; set; }
        public double TotalCost => Items.Sum(p => p.Price);

        public Order(List<Product> items)
        {
            Items = items;
            Status = "Оброблено";
        }
    }

    public class Store : ISearchable
    {
        private List<Product> products = new List<Product>();
        private List<User> users = new List<User>();
        private List<Order> orders = new List<Order>();

        public void AddProduct(Product p) => products.Add(p);
        public void AddUser(User u) => users.Add(u);

        public List<Product> SearchByPrice(double maxPrice) =>
            products.Where(p => p.Price <= maxPrice).ToList();

        public List<Product> SearchByCategory(string category) =>
            products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Product> SearchByRating(double minRating) =>
            products.Where(p => p.Rating >= minRating).ToList();

        public void CreateOrder(User user, List<Product> selectedProducts)
        {
            Order order = new Order(selectedProducts);
            orders.Add(order);
            user.PurchaseHistory.Add(order);
            Console.WriteLine($"Замовлення для {user.Login} створено. Разом: {order.TotalCost} грн.");
        }

        public void DisplayCatalog()
        {
            Console.WriteLine("Каталог товарів:");
            foreach (var p in products) Console.WriteLine(p);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Store shop = new Store();
            shop.AddProduct(new Product("Смартфон", 15000, "Flagship", "Електроніка", 4.9));
            shop.AddProduct(new Product("Навушники", 3000, "Bass boost", "Електроніка", 4.5));
            shop.AddProduct(new Product("Книга", 450, "C# Guide", "Література", 5.0));

            User user = new User("User1", "pass123");
            shop.AddUser(user);

            shop.DisplayCatalog();

            Console.WriteLine("\nРезультати пошуку (Електроніка):");
            var found = shop.SearchByCategory("Електроніка");
            foreach (var f in found) Console.WriteLine(f);

            Console.WriteLine("\nПроцес замовлення:");
            shop.CreateOrder(user, new List<Product> { found[0], found[1] });

            Console.ReadKey();
        }
    }
}