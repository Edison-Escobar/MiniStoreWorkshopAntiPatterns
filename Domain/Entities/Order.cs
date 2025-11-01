using MiniStoreWorkshopAntiPatterns.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Domain.Entities
{
    public class Order
    {
        public string Id;
        public string CustomerId;
        public List<OrderLine> Lines = new();
        public decimal Subtotal;
        public decimal Shipping;
        public decimal Total;
        public string PaymentType;
        public string ShippingType;
        public bool Paid;
    }
}
