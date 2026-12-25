using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Data
{
    public sealed record OrderRow(int OrderId, int CustomerId, string CustomerName,
        string City, DateTime PlacedAt, decimal NetAmount);
}
