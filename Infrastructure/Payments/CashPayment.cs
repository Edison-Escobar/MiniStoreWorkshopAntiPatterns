using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Payments
{
    public class CashPayment
    {
        public bool Charge(decimal amount)
        {
            Console.WriteLine($"[CASH] Pagado {amount:C}");
            return true;
        }
    }
}
