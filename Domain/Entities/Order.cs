using System;
using System.Collections.Generic;
using System.Linq;
using KDSSample.Domain;

namespace KDSSample.Domain.Entities
{
    public class Order
    {
        public string OrderId { get; set; }

        public OrderType OrderType { get; set; }

        public string Zone { get; set; } = "Normal";

        public List<Product> Items { get; set; } = new List<Product>();

        public OrderStatus Status { get; set; } = OrderStatus.InProgress;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        public bool IsReadyToComplete(bool requirePrintForCompletion)
        {
            if (Items == null || Items.Count == 0)
            {
                return true;
            }

            if (requirePrintForCompletion)
            {
                return Items.All(i => i.ItemStatus == ItemStatus.Printed || i.ItemStatus == ItemStatus.Deleted);
            }

            return Items.All(i =>
                i.ItemStatus == ItemStatus.Done ||
                i.ItemStatus == ItemStatus.Printed ||
                i.ItemStatus == ItemStatus.Deleted);
        }
    }
}
