using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.Interfaces
{
    public interface IEmailNotifier
    {
        void SendEmail(string to, string subject, string body);
    }
}
