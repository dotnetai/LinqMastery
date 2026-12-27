using P01.Storefront.Dtos;
using P01.Storefront.Queries;
using System.Text.Json;
using System.Text.Json.Serialization;

#region Custom
//var a = StorefrontSeeder.Generate();
//var b = StorefrontSeeder.Generate();
//Console.WriteLine(a.SequenceEqual(b));  // must print True
//Console.WriteLine(a);
//Console.WriteLine(b);

//using P01.Storefront.Data;

//var customers = StorefrontSeeder.Generate();

//Console.WriteLine($"Customers:    {customers.Count}");
//Console.WriteLine($"With orders:  {customers.Count(c => c.Orders.Count > 0)}");
//Console.WriteLine($"Total orders: {customers.Sum(c => c.Orders.Count)}");
//Console.WriteLine($"Total lines:  {customers.Sum(c => c.Orders.Sum(o => o.Lines.Count))}");
//Console.WriteLine();
//Console.WriteLine("By status:");
//foreach (var g in customers
//    .SelectMany(c => c.Orders)
//    .GroupBy(o => o.Status)
//    .OrderBy(g => g.Key))
//{
//    Console.WriteLine($"  {g.Key,-10} {g.Count()}");
//}

//Console.WriteLine(customers.First());

//using System.Text.Json;
//using P01.Storefront.Data;
//using P01.Storefront.Domain;

//var customers = StorefrontSeeder.Generate();

//var options = new JsonSerializerOptions
//{
//    WriteIndented = true,
//    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
//};

//var path = Path.Combine("Data", "orders.json");
//File.WriteAllText(path, JsonSerializer.Serialize(customers, options));

//Console.WriteLine($"Wrote {new FileInfo(path).Length / 1024} KB to {path}");

//using System.Text.Json;
//using System.Text.Json.Serialization;
//using P01.Storefront.Data;

//var customers = StorefrontSeeder.Generate();

//var json = new JsonSerializerOptions
//{
//    WriteIndented = true,
//    Converters = { new JsonStringEnumConverter() } // show "Paid" not 1
//};

//// Look at the planted cases — you know what to expect
//foreach (var id in new[] { 9001, 9002, 9003, 9004, 9005, 9006 })
//{
//    var c = customers.Single(x => x.Id == id);
//    Console.WriteLine(JsonSerializer.Serialize(c, json));
//    Console.WriteLine(new string('-', 60));
//}

//// A few random ones to spot-check shape and value ranges
//foreach (var c in customers.Take(3))
//{
//    Console.WriteLine(JsonSerializer.Serialize(c, json));
//    Console.WriteLine(new string('-', 60));
//}

//// Totals
//Console.WriteLine($"Customers: {customers.Count}");
//Console.WriteLine($"Orders:    {customers.Sum(c => c.Orders.Count)}");
//Console.WriteLine($"Lines:     {customers.Sum(c => c.Orders.Sum(o => o.Lines.Count))}");
#endregion

var customers = StorefrontSeeder.Generate();

var json = new JsonSerializerOptions
{
    WriteIndented = true,
    Converters = { new JsonStringEnumConverter() }
};

// R1 - revenue order in Q2 2026
var period = (From: new DateOnly(2026, 4, 1), To: new DateOnly(2026, 7, 1));
//var q2 = SalesReportQueries.GetRevenueOrders(customers, period.From, period.To);

//Console.WriteLine($"R1: {q2.Count} revenue orders in Q2 2026");
//foreach (var row in q2.Take(5))
//    Console.WriteLine($"  #{row.OrderId,-6} {row.CustomerName,-25} {row.NetAmount,10:N2}");

// R2 - same period's summary
//var summary = SalesReportQueries.GetPeriodSummary(customers, period.From, period.To);
//Console.WriteLine();
//Console.WriteLine("R2 summary:");
//Console.WriteLine(JsonSerializer.Serialize(summary, json));

// R3 - top 10 orders
//var top = SalesReportQueries.GetTopOrders(customers, 10);
//Console.WriteLine();
//Console.WriteLine("R3: top 10 by value");
//foreach (var row in top)
//    Console.WriteLine($"  #{row.OrderId,-6} {row.NetAmount,10:N2}  {row.PlacedAt:yyyy-MM-dd}");

// R4 - customer revenues
//var revenue = SalesReportQueries.GetCustomerRevenues(customers);

//Console.WriteLine();
//Console.WriteLine("R4: customer lifetime revenue (top 10)");
//Console.WriteLine($"{"Id",5} {"Name",-25} {"Orders",6} {"LifetimeNet",14}");
//foreach (var row in revenue.Take(10))
//    Console.WriteLine($"{row.CustomerId,5} {row.Name,-25} {row.OrderCount,6} {row.LifetimeNet,14:N2}");

//// Prove the "no revenue orders" rule
//var empty = revenue.Count(r => r.OrderCount == 0);
//Console.WriteLine($"\nCustomers with no revenue orders in the list: {empty}");
//Console.WriteLine($"Empty Erin (9001) present? {revenue.Any(r => r.CustomerId == 9001)}");

// R5 - accounting lines
//var lines = SalesReportQueries.GetAccountingLines(customers);

//using var writer = new StreamWriter("accounting.csv");
//writer.WriteLine("OrderId,CustomerName,ProductName,Quantity,NetAmount");
//foreach (var r in lines)
//    writer.WriteLine($"{r.OrderId},{Escape(r.CustomerName)},{Escape(r.ProductName)},{r.Quantity},{r.NetAmount:F2}");

//static string Escape(string s) =>
//    s.Contains(',') || s.Contains('"') ? $"\"{s.Replace("\"", "\"\"")}\"" : s;

//var path = Path.GetFullPath("accounting.csv");
//Console.WriteLine($"Writing CSV to: {path}");