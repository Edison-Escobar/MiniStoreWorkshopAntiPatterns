using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using MiniStoreWorkshopAntiPatterns.Application.Interfaces;


namespace MiniStoreWorkshopAntiPatterns.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEmailNotifier _emailNotifier;

        public List<Product> Products { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        public List<Order> Orders { get; set; } = new();

        public OrderService(IOrderRepository orderRepository, IEmailNotifier emailNotifier)
        {
            _orderRepository = orderRepository;
            _emailNotifier = emailNotifier;
        }

        public void SeedProducts()
        {
            Products = new List<Product> {
                new Product{Sku="P1",Name="Mouse",Price=100m,WeightKg=0.2m},
                new Product{Sku="P2",Name="Teclado",Price=300m,WeightKg=0.8m},
                new Product{Sku="P3",Name="Laptop",Price=6000m,WeightKg=2.5m},
            };
        }

    }
}
