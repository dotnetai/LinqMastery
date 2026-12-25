using P01.Storefront.Data;
using P01.Storefront.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Queries
{
    public static class SalesReportQueries
    {
        public static IReadOnlyList<OrderRow> GetRevenueOrders(
            IEnumerable<Customer> customers, DateOnly from, DateOnly toExclusive)
        {
            var fromDt = from.ToDateTime(TimeOnly.MinValue);
            var toDt = toExclusive.ToDateTime(TimeOnly.MinValue);

            var query = customers
                .SelectMany(c => c.Orders, (c, o) => new { Customer = c, Order = o })
                .Where(x =>
                    (x.Order.PlacedAt >= fromDt && x.Order.PlacedAt < toDt) &&
                    (x.Order.Status == OrderStatus.Paid || x.Order.Status == OrderStatus.Shipped)
                )
                .Select(x => new OrderRow(
                    x.Order.Id,
                    x.Customer.Id,
                    x.Customer.Name,
                    x.Customer.City,
                    x.Order.PlacedAt,
                    Math.Round(
                        x.Order.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 - l.Discount)),
                        2,
                        MidpointRounding.AwayFromZero)
                ))
                .OrderByDescending(r => r.PlacedAt)
                .ThenBy(r => r.CustomerName)
                .ToList();

            return query;
        }

        public static PeriodSummary GetPeriodSummary(
            IEnumerable<Customer> customers,
            DateOnly from,
            DateOnly toExclusive)
        {
            var fromDt = from.ToDateTime(TimeOnly.MinValue);
            var toDt = toExclusive.ToDateTime(TimeOnly.MinValue);

            var query = customers
                .SelectMany(c => c.Orders)
                .Where(o =>
                    (o.PlacedAt >= fromDt && o.PlacedAt < toDt) &&
                    (o.Status == OrderStatus.Paid || o.Status == OrderStatus.Shipped)
                )
                .Select(o => Math.Round(
                    o.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 - l.Discount)),
                    2,
                    MidpointRounding.AwayFromZero)
                )
                .ToList();

            return new PeriodSummary(
                OrderCount: query.Count,
                TotalNet: query.Sum(),
                AverageOrderValue: query.DefaultIfEmpty(0m).Average(),
                SmallestOrder: query.DefaultIfEmpty(0m).Min(),
                LargestOrder: query.DefaultIfEmpty(0m).Max()
            );
        }

        public static IReadOnlyList<OrderRow> GetTopOrders(
            IEnumerable<Customer> customers,
            int n)
        {
            var query = customers
                .SelectMany(c => c.Orders, (c, o) => new { Customer = c, Order = o })
                .Where(x => x.Order.Status == OrderStatus.Paid || x.Order.Status == OrderStatus.Shipped)
                .Select(x => new OrderRow(
                    x.Order.Id,
                    x.Customer.Id,
                    x.Customer.Name,    
                    x.Customer.City,
                    x.Order.PlacedAt,
                    Math.Round(
                        x.Order.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 - l.Discount)),
                        2,
                        MidpointRounding.AwayFromZero)
                ))
                .OrderByDescending(r => r.NetAmount)
                .ThenBy(r => r.PlacedAt)
                .Take(n)
                .ToList();

            return query;
        }

        public static IReadOnlyList<CustomerRevenueRow> GetCustomerRevenues(
            IEnumerable<Customer> customers)
        {
            var query = customers
                .Select(c =>
                {
                    var revenueOrders = c.Orders
                        .Where(o => o.Status is OrderStatus.Paid or OrderStatus.Shipped)
                        .ToList();

                    var lifetimeNet = revenueOrders.Sum(o => Math.Round(
                        o.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 - l.Discount)),
                        2, MidpointRounding.AwayFromZero));
                    var orderCount = revenueOrders.Count;

                    return new CustomerRevenueRow(
                        CustomerId: c.Id,
                        Name: c.Name,
                        LifetimeNet: lifetimeNet,
                        OrderCount: orderCount
                    );
                })
                .OrderByDescending(r => r.LifetimeNet)
                .ThenBy(r => r.Name)
                .ToList();

            return query;
        }

    }
}
