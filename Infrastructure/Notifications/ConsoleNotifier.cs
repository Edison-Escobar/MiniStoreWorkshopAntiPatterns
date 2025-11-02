using System;
using MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications;

using MiniStoreWorkshopAntiPatterns.Application.Interfaces;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications
{

    public class ConsoleNotifier : INotifierFat, IEmailNotifier
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[ConsoleNotifier] EMAIL -> To:{to} | Subject:{subject} | Body:{body}");
        }

        public void SendSms(string phone, string message)
        {
            Console.WriteLine($"[ConsoleNotifier] SMS -> To:{phone} | Message:{message}");
        }

        public void SendPush(string deviceId, string message)
        {
            Console.WriteLine($"[ConsoleNotifier] PUSH -> Device:{deviceId} | Message:{message}");
        }
    }
}
