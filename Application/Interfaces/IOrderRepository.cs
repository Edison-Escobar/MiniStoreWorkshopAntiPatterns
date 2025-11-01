using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.Interfaces
{
    public interface IOrderRepository
    {
        void SaveOrder(Order o);

    }
}
