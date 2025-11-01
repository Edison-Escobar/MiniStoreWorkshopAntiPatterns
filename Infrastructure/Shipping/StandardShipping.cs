using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public class StandardShipping : ShippingBase
    {
        public override decimal CostFor(decimal weight, decimal subtotal)
        {
            return weight * 5m;
        }
    }
}
