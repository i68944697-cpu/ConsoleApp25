using System;
using System.Collections.Generic;
using System.Linq;

namespace isa25 
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    class App
    {
        static void Main()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
                new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
                new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
                new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
                new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
                new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
                new Order { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
                new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
            };

            var expensiveProducts = products
                .Where(p => p.Price > 100)
                .OrderByDescending(p => p.Price)
                .ToList();

            Console.WriteLine("1. Товары дороже 100:");
            foreach (var p in expensiveProducts)
                Console.WriteLine($"- {p.Name}: {p.Price}");

            
            var sortedNames = products
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToList();

            Console.WriteLine("\n2. Названия товаров по алфавиту:");
            Console.WriteLine(string.Join(", ", sortedNames));

            
            var uniqueCustomers = orders
                .Select(o => o.CustomerName)
                .Distinct()
                .ToList();

            Console.WriteLine("\n3. Уникальные покупатели:");
            Console.WriteLine(string.Join(", ", uniqueCustomers));

            
            var categoryStats = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price)
                })
                .ToList();

            Console.WriteLine("\n4. Статистика по категориям:");
            foreach (var stat in categoryStats)
                Console.WriteLine($"- {stat.Category}: кол-во = {stat.Count}, средняя цена = {stat.AveragePrice:F2}");

            
            var orderDetails = orders
                .Join(
                    products,
                    order => order.ProductId,
                    product => product.Id,
                    (order, product) => new
                    {
                        order.CustomerName,
                        ProductName = product.Name,
                        order.Quantity,
                        TotalCost = product.Price * order.Quantity
                    })
                .ToList();

            Console.WriteLine("\n5. Детализация заказов:");
            foreach (var item in orderDetails)
                Console.WriteLine($"- {item.CustomerName} купил(а) {item.ProductName} ({item.Quantity} шт.) на сумму {item.TotalCost}");

            Console.ReadKey();
        }
    }
}
