using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Data
{
    public sealed record AccountingLineRow(
        int OrderId, string CustomerName, string ProductName,
        int Quantity, decimal NetAmount);
}
