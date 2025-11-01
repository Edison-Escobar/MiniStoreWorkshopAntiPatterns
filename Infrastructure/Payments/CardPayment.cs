using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Payments
{
    public class CardPayment
    {
        public bool Charge(decimal amount)
        {
            Console.WriteLine($"[CARD] Cobrado {amount:C}");
            return true;
        }
    }
}
