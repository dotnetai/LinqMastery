using Bogus;
using P01.Storefront.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Dtos
{
    public static class StorefrontSeeder
    {
        // The data is a snapshot taken on this date. Never read the clock.
        public static readonly DateTime DataEnd = new(2026, 12, 31);

        private static readonly string[] Categories =
        [
            "Electronics", "Clothing", "Books", "Home & Kitchen", "Sports", "Toys"
        ];

        private static readonly string[] Cities =
        [
            "Tashkent", "Samarkand", "Bukhara", "Andijan",
            "Fergana", "Namangan", "Nukus", "Angren", "Almalyk"
        ];

        private static readonly string[] ProductNames =
        [
            "Laptop", "Smartphone", "Headphones", "Keyboard", "Mouse", "Monitor",
            "Backpack", "T-Shirt", "Book", "Desk Lamp", "Running Shoes", "Water Bottle"
        ];

        public static IReadOnlyList<Customer> Generate(
            int seed = 1,
            int customerCount = 200,
            int orderCount = 2000)
        {
            // Global seed. Must come before any Faker<T>.
            Randomizer.Seed = new Random(seed);

            // ----------------- Customers ----------------
            var customerFaker = new Faker<Customer>("en")
                .CustomInstantiator(f => new Customer(
                    Id: 0, // assigned after generation
                    Name: f.Name.FullName(),
                    City: f.PickRandom(Cities),
                    JoinedOn: DateOnly.FromDateTime(
                        f.Date.Between(DataEnd.AddYears(-5), DataEnd)),
                    Orders: []
                ));

            var customers = customerFaker
                .Generate(customerCount)
                .Select((c, i) => c with { Id = i + 1 })
                .ToList();

            // ----------------- Orders ----------------
            var orderFaker = new Faker<Order>("en")
                .CustomInstantiator(f => new Order(
                    Id: 0, // assigned after generation
                    CustomerId: f.PickRandom(customers).Id,
                    PlacedAt: f.Date.Between(DataEnd.AddYears(-2), DataEnd),
                    Status: f.PickRandom<OrderStatus>(),
                    Lines: GenerateOrderLines(f.Random.Int(2, 4))));

            var orders = orderFaker
                .Generate(orderCount)
                .Select((o, i) => o with { Id = i + 1 })
                .ToList();

            // -------- Attach orders to customers in one pass --------
            var ordersByCustomer = orders.ToLookup(o => o.CustomerId);

            var attached = customers
                .Select(c => c with { Orders = [.. ordersByCustomer[c.Id]] })
                .ToList();

            // -------- Planted cases (stable ids) --------
            attached.AddRange(PlantedCustomers());

            return attached;
        }

        private static List<OrderLine> GenerateOrderLines(int count)
        {
            var lineFaker = new Faker<OrderLine>("en")
                .CustomInstantiator(f => new OrderLine(
                    ProductId: f.Random.Int(1, 100),
                    ProductName: f.PickRandom(ProductNames),
                    Category: f.PickRandom(Categories),
                    Quantity: f.Random.Int(1, 5),
                    UnitPrice: f.Random.Decimal(10m, 2000m),
                    Discount: f.Random.Decimal(0m, 0.30m)));

            return lineFaker.Generate(count);
        }

        // Hand-written fixture. Your tests pin to these ids, not to random rows.
        private static IReadOnlyList<Customer> PlantedCustomers()
        {
            var periodEnd = new DateTime(2026, 7, 1); // exclusive upper bound
            var endMidnight = new DateTime(2026, 6, 30, 0, 0, 0);

            return
            [
                // 9001: customer with no orders at all
                new Customer(
                Id: 9001,
                Name: "Empty Erin",
                City: "Tashkent",
                JoinedOn: new DateOnly(2024, 1, 1),
                Orders: []),

                // 9002: two revenue orders with the same net value (100.00 each)
                new Customer(
                    Id: 9002,
                    Name: "Tie Breaker",
                    City: "Samarkand",
                    JoinedOn: new DateOnly(2024, 2, 1),
                    Orders:
                    [
                        new Order(
                            Id: 90001,
                            CustomerId: 9002,
                            PlacedAt: new DateTime(2026, 5, 10, 12, 0, 0),
                            Status: OrderStatus.Paid,
                            Lines:
                            [
                                new OrderLine(1001, "Mug", "Home & Kitchen",
                                    Quantity: 2, UnitPrice: 50m, Discount: 0m)
                            ]),
                        new Order(
                            Id: 90002,
                            CustomerId: 9002,
                            PlacedAt: new DateTime(2026, 5, 11, 9, 0, 0),
                            Status: OrderStatus.Paid,
                            Lines:
                            [
                                new OrderLine(1002, "Notebook", "Books",
                                    Quantity: 1, UnitPrice: 100m, Discount: 0m)
                            ]),
                    ]),

                // 9003: one line with a 100% discount -> net 0
                new Customer(
                    Id: 9003,
                    Name: "Hundred Percent",
                    City: "Bukhara",
                    JoinedOn: new DateOnly(2024, 3, 1),
                    Orders:
                    [
                        new Order(
                            Id: 90003,
                            CustomerId: 9003,
                            PlacedAt: new DateTime(2026, 4, 1, 10, 0, 0),
                            Status: OrderStatus.Paid,
                            Lines:
                            [
                                new OrderLine(1003, "Promo Bundle", "Toys",
                                    Quantity: 1, UnitPrice: 500m, Discount: 1m)
                            ]),
                    ]),

                // 9004: order placed at exactly midnight on the period end
                // Expected: INCLUDED in [periodStart, 2026-07-01) tests
                // Expected: EXCLUDED when the upper bound is 2026-06-30
                new Customer(
                    Id: 9004,
                    Name: "Boundary Bob",
                    City: "Andijan",
                    JoinedOn: new DateOnly(2024, 4, 1),
                    Orders:
                    [
                        new Order(
                            Id: 90004,
                            CustomerId: 9004,
                            PlacedAt: endMidnight,
                            Status: OrderStatus.Paid,
                            Lines:
                            [
                                new OrderLine(1004, "Keyboard", "Electronics",
                                    Quantity: 1, UnitPrice: 200m, Discount: 0m)
                            ]),
                    ]),

                // 9005: city in mixed case; R6 must still match "tashkent"
                new Customer(
                    Id: 9005,
                    Name: "Case Carlos",
                    City: "tAsHkEnT",
                    JoinedOn: new DateOnly(2024, 5, 1),
                    Orders:
                    [
                        new Order(
                            Id: 90005,
                            CustomerId: 9005,
                            PlacedAt: new DateTime(2026, 5, 15, 14, 0, 0),
                            Status: OrderStatus.Shipped,
                            Lines:
                            [
                                new OrderLine(1005, "Backpack", "Clothing",
                                    Quantity: 1, UnitPrice: 150m, Discount: 0.10m)
                            ]),
                    ]),

                // 9006: a Returned order, for the finance-rule extra challenge
                new Customer(
                    Id: 9006,
                    Name: "Return Rita",
                    City: "Fergana",
                    JoinedOn: new DateOnly(2024, 6, 1),
                    Orders:
                    [
                        new Order(
                            Id: 90006,
                            CustomerId: 9006,
                            PlacedAt: new DateTime(2026, 7, 1, 11, 0, 0),
                            Status: OrderStatus.Returned,
                            Lines:
                            [
                                new OrderLine(1006, "Monitor", "Electronics",
                                    Quantity: 1, UnitPrice: 300m, Discount: 0m)
                            ]),
                    ]),
            ];
        }

    } 
}
   