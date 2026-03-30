using System.Collections.Generic;
using KDSSample.Domain;
using KDSSample.Domain.Entities;

namespace KDSSample.Services
{
    public class HomeOrderQueue
    {
        private readonly Queue<Order> _waitingQueue = new Queue<Order>();
        private readonly List<Order> _homeOrders = new List<Order>();

        public IReadOnlyList<Order> HomeOrders => _homeOrders;

        public void Initialize(IEnumerable<Order> incomingOrders, int homeCapacity)
        {
            _waitingQueue.Clear();
            _homeOrders.Clear();

            foreach (var order in incomingOrders)
            {
                if (order.Status == OrderStatus.InProgress)
                {
                    _waitingQueue.Enqueue(order);
                }
            }

            FillHome(homeCapacity);
        }

        public void CompleteOrderAt(int homeIndex, int homeCapacity, IList<Order> completedOrders)
        {
            if (homeIndex < 0 || homeIndex >= _homeOrders.Count)
            {
                return;
            }

            var completed = _homeOrders[homeIndex];
            completed.Status = OrderStatus.Completed;
            completed.CompletedAt = System.DateTime.Now;
            completedOrders.Add(completed);
            _homeOrders.RemoveAt(homeIndex);
            FillHome(homeCapacity);
        }

        public bool ReturnOrderToHome(Order order)
        {
            if (order == null)
            {
                return false;
            }

            // Append the returned order to the end of the home orders list
            _homeOrders.Add(order);
            return true;
        }

        public bool RemoveOrderAt(int homeIndex, int homeCapacity)
        {
            if (homeIndex < 0 || homeIndex >= _homeOrders.Count)
            {
                return false;
            }

            _homeOrders.RemoveAt(homeIndex);
            FillHome(homeCapacity);
            return true;
        }

        private void FillHome(int homeCapacity)
        {
            // Keep all in-progress orders in Home so UI pagination can show page 2+.
            while (_waitingQueue.Count > 0)
            {
                _homeOrders.Add(_waitingQueue.Dequeue());
            }
        }
    }
}
