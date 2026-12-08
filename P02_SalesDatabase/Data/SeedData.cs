using P02_SalesDatabase.Models;
using System.Linq;
namespace P02_SalesDatabase.Data
{
    public static class SeedData
    {
        public static void Initialize(SalesContext context)
        {
            if (context.Products.Any())
            {
                return;
            }

            // Seed the database with initial data
            Random random = new Random();

            Product product1 = new Product()
            {
                Name = "Laptop",
                Quantity = random.Next(1, 20),
                Price = random.Next(10000, 30000)
            };

            Product product2 = new Product()
            {
                Name = "Keyboard",
                Quantity = random.Next(1, 20),
                Price = random.Next(200, 1000)
            };

            Product product3 = new Product()
            {
                Name = "Mouse",
                Quantity = random.Next(1, 20),
                Price = random.Next(100, 500)
            };

            context.Products.AddRange(product1, product2, product3);

            // Seed customers
            Customer customer1 = new Customer()
            {
                Name = "Ahmed Mohamed",
                Email = "ahmed@example.com",
                CreaditCardNumber = "1111222233334444"
            };

            Customer customer2 = new Customer()
            {
                Name = "Omar Ali",
                Email = "omar@example.com",
                CreaditCardNumber = "5555666677778888"
            };

            Customer customer3 = new Customer()
            {
                Name = "Mona Hassan",
                Email = "mona@example.com",
                CreaditCardNumber = "9999000011112222"
            };

            context.Customers.AddRange(customer1, customer2, customer3);

            // Seed stores
            Store store1 = new Store()
            {
                Name = "Cairo Store"
            };

            Store store2 = new Store()
            {
                Name = "Giza Store"
            };

            Store store3 = new Store()
            {
                Name = "Alex Store"
            };

            context.Stores.AddRange(store1, store2, store3);

            // Seed sales
            Sale sale1 = new Sale()
            {
                Date = DateTime.Now,
                Product = product1,
                Customer = customer1,
                Store = store1
            };

            Sale sale2 = new Sale()
            {
                Date = DateTime.Now,
                Product = product2,
                Customer = customer2,
                Store = store2
            };

            Sale sale3 = new Sale()
            {
                Date = DateTime.Now,
                Product = product3,
                Customer = customer1,
                Store = store3
            };

            context.Sales.AddRange(sale1, sale2, sale3);

            context.SaveChanges();
        }
    }
}
