using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Payments
{
    public class CryptoPayment
    {
        public bool Charge(decimal amount)
        {
            Console.WriteLine($"[CRYPTO] Transferencia confirmada {amount:C}");
            return true;
        }
    }
}
