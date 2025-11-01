using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Shipping
{
    public abstract class ShippingBase
    {
        // Contrato poco claro, hijas pueden lanzar por flujos esperables (LSP roto)
        public virtual decimal CostFor(decimal totalWeightKg, decimal subtotal)
        {
            if (totalWeightKg < 0) throw new InvalidOperationException("Peso inválido");
            return 0;
        }
        public virtual void Ship(string address, decimal totalWeightKg)
        {
            // algunas hijas no soportarán >2kg y lanzarán excepción
        }
    }
}
