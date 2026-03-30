using System;
using System.Collections.Generic;
using System.Linq;
using KDSSample.Domain.Entities;

namespace KDSSample.Domain
{
    public class OrderDomainService
    {
        public bool CanCompleteOnDetailExit(Order order)
        {
            if (order == null || order.Items == null || order.Items.Count == 0)
            {
                return false;
            }

            return order.Items.All(i =>
                i.ItemStatus == ItemStatus.Done ||
                i.ItemStatus == ItemStatus.Printed ||
                i.ItemStatus == ItemStatus.Deleted);
        }

        public bool ToggleItemDone(Order order, int itemIndex, out int normalizedIndex)
        {
            normalizedIndex = itemIndex;

            if (order == null || order.Items == null || order.Items.Count == 0)
            {
                normalizedIndex = -1;
                return false;
            }

            normalizedIndex = Math.Max(0, Math.Min(itemIndex, order.Items.Count - 1));
            var item = order.Items[normalizedIndex];

            if (item.ItemStatus == ItemStatus.Pending)
            {
                item.ItemStatus = ItemStatus.Done;
                return true;
            }

            if (item.ItemStatus == ItemStatus.Done)
            {
                item.ItemStatus = ItemStatus.Pending;
                return true;
            }

            return false;
        }

        public IReadOnlyList<int> MarkDoneItemsAsPrinted(Order order, IEnumerable<int> selectedIndices)
        {
            var printed = new List<int>();

            if (order == null || order.Items == null || selectedIndices == null)
            {
                return printed;
            }

            foreach (var itemIndex in selectedIndices.Distinct().OrderBy(i => i))
            {
                if (itemIndex < 0 || itemIndex >= order.Items.Count)
                {
                    continue;
                }

                var item = order.Items[itemIndex];
                if (item.ItemStatus == ItemStatus.Done)
                {
                    item.ItemStatus = ItemStatus.Printed;
                    printed.Add(itemIndex);
                }
            }

            return printed;
        }

        public void ResetItemsToPending(Order order)
        {
            if (order == null || order.Items == null) return;

            foreach (var item in order.Items)
            {
                if (item.ItemStatus == ItemStatus.Done || item.ItemStatus == ItemStatus.Printed)
                    item.ItemStatus = ItemStatus.Pending;
            }
        }

        public bool DeleteItem(Order order, ref int selectedItemIndex)
        {
            if (order == null || order.Items == null)
            {
                return false;
            }

            if (selectedItemIndex < 0 || selectedItemIndex >= order.Items.Count)
            {
                return false;
            }

            var item = order.Items[selectedItemIndex];
            if (item.ItemStatus == ItemStatus.Deleted)
            {
                item.ItemStatus = ItemStatus.Pending;
                return true;
            }

            item.ItemStatus = ItemStatus.Deleted;
            return true;
        }
    }
}