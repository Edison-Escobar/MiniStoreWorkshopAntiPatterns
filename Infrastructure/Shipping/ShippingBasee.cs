using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public abstract class ShippingBasee
    {
        public abstract decimal CostFor(decimal weight, decimal subtotal);
        public virtual void Ship(string address, decimal weight)
        {
            Console.WriteLine($"Enviado a {address} ({weight}kg)");
        }
    }
}
