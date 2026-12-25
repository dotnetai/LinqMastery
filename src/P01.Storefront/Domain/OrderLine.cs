using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Domain
{
    public sealed record OrderLine(int ProductId, string ProductName, string Category,
        int Quantity, decimal UnitPrice, decimal Discount);
}
