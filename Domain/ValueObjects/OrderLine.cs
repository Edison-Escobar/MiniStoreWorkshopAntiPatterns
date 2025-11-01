using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Domain.ValueObjects
{
    public class OrderLine
    {
        public string Sku;
        public int Qty;
        public decimal UnitPrice;
        public decimal WeightKg; // duplicado
    }
}
