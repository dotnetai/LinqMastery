using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01.Storefront.Domain
{
    public sealed record Customer(int Id, string Name, string City, DateOnly JoinedOn, List<Order> Orders);
}
