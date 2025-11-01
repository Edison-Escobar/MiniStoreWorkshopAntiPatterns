using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public class ExpressShipping : ShippingBase
    {
        public override decimal CostFor(decimal weight, decimal subtotal)
        {
            return 50m + weight * 10m;
        }
    }
}
