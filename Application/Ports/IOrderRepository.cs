using System.Collections.Generic;
using KDSSample.Domain;
using KDSSample.Domain.Entities;

namespace KDSSample.Application.Ports
{
    public interface IOrderRepository
    {
        IReadOnlyList<Order> LoadOrders(OrderSource source);
    }
}