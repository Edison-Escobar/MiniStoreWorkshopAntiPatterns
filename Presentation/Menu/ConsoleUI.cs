using MiniStoreWorkshopAntiPatterns.Application.Services;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Presentation.Menu
{
    public static class ConsoleUI
    {
        public static void Run()
        {
            var repo = new FileRepo();
            var notifier = new ConsoleNotifier();
            var orderService = new OrderService(repo, notifier);
            orderService.Seed();

            while (true)
            {
                Console.WriteLine("\n=== MINI STORE ===");
                Console.WriteLine("1) Listar productos");
                Console.WriteLine("2) Registrar cliente");
                Console.WriteLine("3) Crear pedido y pagar");
                Console.WriteLine("4) Listar pedidos");
                Console.WriteLine("0) Salir");
                Console.Write("> ");
                var op = Console.ReadLine();

                if (op == "0") break;

                switch (op)
                {
                    case "1":
                        orderService.ListProducts();
                        break;

                    case "2":
                        Console.Write("Nombre: ");
                        var name = Console.ReadLine() ?? "";
                        Console.Write("Email: ");
                        var email = Console.ReadLine() ?? "";
                        Console.Write("Teléfono: ");
                        var phone = Console.ReadLine() ?? "";
                        orderService.RegisterCustomer(name, email, phone);
                        break;

                    case "3":
                        Console.Write("Id Cliente: ");
                        var cid = Console.ReadLine() ?? "";
                        Console.Write("Sku Producto: ");
                        var sku = Console.ReadLine() ?? "";
                        Console.Write("Cantidad: ");
                        var qtyStr = Console.ReadLine() ?? "1";
                        int.TryParse(qtyStr, out var qty);
                        Console.Write("Promo (standard/bf/vip/employee): ");
                        var promo = Console.ReadLine();
                        Console.Write("Pago (card/cash/crypto): ");
                        var payment = Console.ReadLine();
                        Console.Write("Envío (standard/express/drone): ");
                        var ship = Console.ReadLine();

                        orderService.CreateOrderAndPay(cid, sku, qty, promo, payment, ship);
                        break;

                    case "4":
                        orderService.ListOrders();
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
            }

            Console.WriteLine("Gracias por usar MiniStore.");
        }
    }
}
