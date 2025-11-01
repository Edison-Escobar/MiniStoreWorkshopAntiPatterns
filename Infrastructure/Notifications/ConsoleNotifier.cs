using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications
{
    public class ConsoleNotifier : INotifierFat
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[EMAIL to {to}] {subject}: {body}");
        }
    }
}
