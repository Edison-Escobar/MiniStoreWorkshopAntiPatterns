using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using MiniStoreWorkshopAntiPatterns.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Persistence
{
    public interface IOrderRepository
    {
        void SaveOrder(Order o);
    }
}
