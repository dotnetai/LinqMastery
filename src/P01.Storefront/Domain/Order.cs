using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Domain
{
    public sealed record Order(int Id, int CustomerId, DateTime PlacedAt, OrderStatus Status, List<OrderLine> Lines);
}
