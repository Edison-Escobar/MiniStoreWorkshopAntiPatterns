using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using MiniStoreWorkshopAntiPatterns.Application.Interfaces;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications;


namespace MiniStoreWorkshopAntiPatterns.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEmailNotifier _emailNotifier;
        private Infrastructure.Persistence.IOrderRepository repo;
        private INotifierFat notifier;
        private IEmailNotifier? emailNotifier;
        private List<Order> orders = new();

        public List<Product> Products { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        public List<Order> Orders => orders;

        public void SetOrders(List<Order> value)
        {
            orders = value;
        }

        public OrderService(Infrastructure.Persistence.IOrderRepository repo, IOrderRepository orderRepository, IEmailNotifier emailNotifier)
        {
            _orderRepository = orderRepository;
            _emailNotifier = emailNotifier;
            this.repo = repo;
        }

        public OrderService(Infrastructure.Persistence.IOrderRepository repo, INotifierFat notifier, IEmailNotifier emailNotifier)
        {
            this.repo = repo;
            this.notifier = notifier;
            this.emailNotifier = emailNotifier;
        }
        
        public OrderService(Infrastructure.Persistence.FileRepo repo, ConsoleNotifier notifier)
        {
            this.repo = repo;
            this.notifier = notifier;
        }

        public void SeedProducts()
        {
            Products = new List<Product> {
                    new Product{Sku="P1",Name="Mouse",Price=100m,WeightKg=0.2m},
                    new Product{Sku="P2",Name="Teclado",Price=300m,WeightKg=0.8m},
                    new Product{Sku="P3",Name="Laptop",Price=6000m,WeightKg=2.5m},
                };
        }

        internal void CreateOrderAndPay(string cid, string sku, int qty, string? promo, string? payment, string? ship)
        {
            throw new NotImplementedException();
        }

        internal void ListOrders()
        {
            throw new NotImplementedException();
        }

        internal void ListProducts()
        {
            throw new NotImplementedException();
        }

        internal void RegisterCustomer(string name, string email, string phone)
        {
            throw new NotImplementedException();
        }

        internal void Seed()
        {
            SeedProducts();
        }
    }
}
