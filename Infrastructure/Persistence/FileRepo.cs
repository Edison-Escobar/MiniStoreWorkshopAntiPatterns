using MiniStoreWorkshopAntiPatterns.Application.Interfaces;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Persistence
{
    public class FileRepo : IOrderRepository
    {
        public void SaveOrder(Order o)
        {
            Directory.CreateDirectory("db");
            var line = $"{o.Id};{o.CustomerId};{o.Subtotal};{o.Shipping};{o.Total};{o.PaymentType};{o.ShippingType};{o.Paid}";
            File.AppendAllLines("db/orders.csv", new[] { line });
        }
    }
}
