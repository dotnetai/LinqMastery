using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Data
{
    public sealed record PeriodSummary(
        int OrderCount, decimal TotalNet, decimal AverageOrderValue,
        decimal SmallestOrder, decimal LargestOrder);
}
