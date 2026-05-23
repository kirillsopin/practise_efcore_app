using Shop;
using Microsoft.EntityFrameworkCore;

namespace practise_efcore_app
{
    public class Program
    {
        static void Main(string[] args)
        {
            var context = new ShopDbContext();
            var service = new ServiceShop(context);

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            if (!service.GetAllClients().Any())
            {
                service.AddClient(new Client
                {
                    Name = "Марія",
                    Email = "maria@gmail.com"
                });

                service.AddClient(new Client
                {
                    Name = "Андрій",
                    Email = "andriy@gmail.com"
                });

                service.AddClient(new Client
                {
                    Name = "Олександр",
                    Email = "alex@gmail.com"
                });
            }

            if (!service.GetAllProducts().Any())
            {
                service.AddProduct(new Product
                {
                    Name = "Laptop",
                    Price = 50000
                });

                service.AddProduct(new Product
                {
                    Name = "Mouse",
                    Price = 1200
                });

                service.AddProduct(new Product
                {
                    Name = "Keyboard",
                    Price = 2500
                });

                service.AddProduct(new Product
                {
                    Name = "Monitor",
                    Price = 10000
                });

                service.AddProduct(new Product
                {
                    Name = "Headphones",
                    Price = 3200
                });

                service.AddProduct(new Product
                {
                    Name = "Microphone",
                    Price = 4500
                });

                service.AddProduct(new Product
                {
                    Name = "Webcam",
                    Price = 2800
                });
            }

            if (!service.GetAllOrders().Any())
            {
                var maria = service.GetAllClients()
                    .FirstOrDefault(c => c.Name == "Марія");

                var andriy = service.GetAllClients()
                    .FirstOrDefault(c => c.Name == "Андрій");

                var alex = service.GetAllClients()
                    .FirstOrDefault(c => c.Name == "Олександр");

                var laptop = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Laptop");

                var mouse = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Mouse");

                var keyboard = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Keyboard");

                var monitor = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Monitor");

                var headphones = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Headphones");

                var microphone = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Microphone");

                var webcam = service.GetAllProducts()
                    .FirstOrDefault(p => p.Name == "Webcam");

                var order1 = new Order
                {
                    ClientId = maria.Id,
                    Products = new List<Product>
                    {
                        laptop,
                        mouse
                    }
                };

                var order2 = new Order
                {
                    ClientId = maria.Id,
                    Products = new List<Product>
                    {
                        monitor,
                        headphones
                    }
                };

                var order3 = new Order
                {
                    ClientId = andriy.Id,
                    Products = new List<Product>
                    {
                        keyboard,
                        mouse
                    }
                };

                var order4 = new Order
                {
                    ClientId = alex.Id,
                    Products = new List<Product>
                    {
                        microphone,
                        webcam
                    }
                };

                service.AddOrder(order1);
                service.AddOrder(order2);
                service.AddOrder(order3);
                service.AddOrder(order4);
            }

            // 1
            var expensiveProducts = service.GetAllProducts()
                .Where(p => p.Price > 500)
                .ToList();

            Console.WriteLine("1");

            foreach (var product in expensiveProducts)
            {
                Console.WriteLine(product);
            }

            // 2
            var clientsWithA = service.GetAllClients()
                .Where(c => c.Name.StartsWith("А"))
                .ToList();

            Console.WriteLine("\n2");

            foreach (var client in clientsWithA)
            {
                Console.WriteLine(client);
            }

            // 3
            var totalProducts = service.GetAllOrders()
                .Include(o => o.Products)
                .Sum(o => o.Products.Count);

            Console.WriteLine("\n3");
            Console.WriteLine(totalProducts);

            // 4
            var products = service.GetAllProducts().ToList();

            decimal averagePrice = 0;

            if (products.Any())
            {
                averagePrice = products.Average(p => p.Price);
            }

            Console.WriteLine("\n4");
            Console.WriteLine(averagePrice);

            // 5
            var mariaProducts = service.GetAllOrders()
                .Include(o => o.Client)
                .Include(o => o.Products)
                .Where(o => o.Client != null && o.Client.Name == "Марія")
                .SelectMany(o => o.Products)
                .Distinct()
                .ToList();

            Console.WriteLine("\n5");

            foreach (var product in mariaProducts)
            {
                Console.WriteLine(product);
            }

            // 6
            var topClient = service.GetAllOrders()
                .Include(o => o.Client)
                .GroupBy(o => o.Client)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            Console.WriteLine("\n6");
            Console.WriteLine(topClient);

            // 10
            var richClients = service.GetAllOrders()
                .Include(o => o.Client)
                .Include(o => o.Products)
                .Where(o => o.Products.Sum(p => p.Price) > 1000)
                .Select(o => o.Client)
                .Distinct()
                .ToList();

            Console.WriteLine("\n10");

            foreach (var client in richClients)
            {
                Console.WriteLine(client);
            }

            // 11
            var mostExpensiveProduct = service.GetAllProducts()
                .OrderByDescending(p => p.Price)
                .FirstOrDefault();

            Console.WriteLine("\n11");
            Console.WriteLine(mostExpensiveProduct);

            // 13
            var averageOrderSize = service.GetAllOrders()
                .Include(o => o.Products)
                .Average(o => o.Products.Count);

            Console.WriteLine("\n13");
            Console.WriteLine(averageOrderSize);

            // 14
            var ordersPerClient = service.GetAllOrders()
                .Include(o => o.Client)
                .GroupBy(o => o.Client.Name)
                .Select(g => new
                {
                    ClientName = g.Key,
                    OrderCount = g.Count()
                })
                .ToList();

            Console.WriteLine("\n14");

            foreach (var item in ordersPerClient)
            {
                Console.WriteLine($"{item.ClientName} - {item.OrderCount}");
            }

            // 16
            var productsMultiple100 = service.GetAllProducts()
                .Where(p => p.Price % 100 == 0)
                .ToList();

            Console.WriteLine("\n16");

            foreach (var product in productsMultiple100)
            {
                Console.WriteLine(product);
            }

            // 19
            var totalOrdersSum = service.GetAllOrders()
                .Include(o => o.Products)
                .Sum(o => o.Products.Sum(p => p.Price));

            Console.WriteLine("\n19");
            Console.WriteLine(totalOrdersSum);

            Console.ReadKey();
        }
    }
}