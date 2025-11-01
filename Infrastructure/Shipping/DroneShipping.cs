using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public class DroneShipping : ShippingBase

    {
        public override decimal CostFor(decimal weight, decimal subtotal)
        {
            return 100m + weight * 15m;
        }

        public override void Ship(string address, decimal weight)
        {
            Console.WriteLine($"[DRONE] Entrega aérea a {address} ({weight}kg)");
        }
    }
}
