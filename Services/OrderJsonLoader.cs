using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Script.Serialization;
using KDSSample.Application.Ports;
using KDSSample.Domain;
using KDSSample.Domain.Entities;

namespace KDSSample.Services
{
    public class OrderJsonLoader : IOrderRepository
    {
        private static readonly Random _random = new Random();

        public IReadOnlyList<Order> LoadOrders(OrderSource source)
        {
            var path = ResolveOrdersFilePath(source);

            try
            {
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    var serializer = new JavaScriptSerializer();
                    var payload = serializer.Deserialize<OrderPayload>(json);
                    if (payload != null && payload.Orders != null && payload.Orders.Count > 0)
                    {
                        ApplyImportedOrderMetadata(payload.Orders, source);
                        return payload.Orders;
                    }
                }
            }
            catch
            {
                // Ignore parse errors and fallback to demo data.
            }

            var demo = BuildDemoOrders();
            ApplyImportedOrderMetadata(demo, source);
            return demo;
        }

        private static string ResolveOrdersFilePath(OrderSource source)
        {
            var key = source == OrderSource.Frontend ? "frontendOrdersFile" : "backendOrdersFile";
            var fallback = source == OrderSource.Frontend ? "frontend-orders.json" : "backend-orders.json";
            var fileName = ConfigurationManager.AppSettings[key];

            if (string.IsNullOrWhiteSpace(fileName))
            {
                fileName = fallback;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        private static void ApplyImportedOrderMetadata(IEnumerable<Order> orders, OrderSource source)
        {
            var baseOffset = source == OrderSource.Frontend
                ? TimeSpan.FromSeconds(30)
                : TimeSpan.FromSeconds(60);

            foreach (var order in orders)
            {
                if (order == null)
                {
                    continue;
                }

                if (order.CreatedAt == default(DateTime))
                {
                    order.CreatedAt = DateTime.Now;
                }

                var randomOffset = TimeSpan.FromSeconds(_random.Next(5, 61));
                var completionOffset = baseOffset.Add(randomOffset);
                order.CompletedAt = order.CreatedAt.Add(completionOffset);
                if (string.IsNullOrWhiteSpace(order.Zone))
                {
                    order.Zone = "Normal";
                }
            }
        }

        private static List<Order> BuildDemoOrders()
        {
            return new List<Order>
            {
                new Order
                {
                    OrderId = "Takeout #001",
                    OrderType = OrderType.Takeout,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Cheeseburger", Modifiers = "[GLUTEN-FREE]" },
                        new Product { ProductName = "Fries", Modifiers = "" },
                        new Product { ProductName = "Cola", Modifiers = "No Ice" }
                    }
                },
                new Order
                {
                    OrderId = "Dine-in #003",
                    OrderType = OrderType.DineIn,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Ham Salad", Modifiers = "[PEANUTS ALLERGY]" },
                        new Product { ProductName = "Soup", Modifiers = "Extra Hot" }
                    }
                },
                new Order
                {
                    OrderId = "Takeout #007",
                    OrderType = OrderType.Takeout,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Chicken Wrap", Modifiers = "No Onion" },
                        new Product { ProductName = "Orange Juice", Modifiers = "" }
                    }
                },
                new Order
                {
                    OrderId = "Dine-in #009",
                    OrderType = OrderType.DineIn,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Pasta", Modifiers = "Extra Cheese" },
                        new Product { ProductName = "Lemon Tea", Modifiers = "" }
                    }
                },
                new Order
                {
                    OrderId = "Takeout #011",
                    OrderType = OrderType.Takeout,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Fish Burger", Modifiers = "No Pickles" },
                        new Product { ProductName = "Salad", Modifiers = "[PEANUTS ALLERGY]" }
                    }
                },
                new Order
                {
                    OrderId = "Dine-in #014",
                    OrderType = OrderType.DineIn,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Mushroom Risotto", Modifiers = "No Garlic" },
                        new Product { ProductName = "Sparkling Water", Modifiers = "" }
                    }
                },
                new Order
                {
                    OrderId = "Takeout #016",
                    OrderType = OrderType.Takeout,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Beef Bowl", Modifiers = "Extra Sauce" },
                        new Product { ProductName = "Green Tea", Modifiers = "No Sugar" }
                    }
                },
                new Order
                {
                    OrderId = "Dine-in #018",
                    OrderType = OrderType.DineIn,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Grilled Salmon", Modifiers = "[GLUTEN-FREE]" },
                        new Product { ProductName = "Mashed Potato", Modifiers = "" }
                    }
                },
                new Order
                {
                    OrderId = "Takeout #020",
                    OrderType = OrderType.Takeout,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Veggie Sandwich", Modifiers = "No Mayo" },
                        new Product { ProductName = "Apple Juice", Modifiers = "" }
                    }
                },
                new Order
                {
                    OrderId = "Dine-in #022",
                    OrderType = OrderType.DineIn,
                    Items = new List<Product>
                    {
                        new Product { ProductName = "Chicken Steak", Modifiers = "Medium Rare" },
                        new Product { ProductName = "Caesar Salad", Modifiers = "No Croutons" }
                    }
                }
            };
        }

        private class OrderPayload
        {
            public List<Order> Orders { get; set; }
        }
    }
}
