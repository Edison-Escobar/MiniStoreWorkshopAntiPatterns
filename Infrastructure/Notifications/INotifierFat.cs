using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Notifications
{
    public interface INotifierFat
    {
        void SendEmail(string to, string subject, string body);
        void SendSms(string phone, string message);
        void SendPush(string deviceId, string message);
    }

    public class NotifierFat : INotifierFat
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[EMAIL to {to}] {subject}: {body}");
        }

        public void SendSms(string phone, string message)
        {
            Console.WriteLine($"[SMS to {phone}] {message}");
        }

        public void SendPush(string deviceId, string message)
        {
            Console.WriteLine($"[PUSH to {deviceId}] {message}");
        }
    }
}
