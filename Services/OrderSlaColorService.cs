using System;
using System.Drawing;
using KDSSample.Domain.Entities;

namespace KDSSample.Services
{
    public class OrderSlaColorService
    {
        public Color ResolveCardColor(Order order, DateTime now)
        {
            if (order == null)
            {
                return Color.LightGray;
            }

            return ResolveCardColor(order.CreatedAt, order.CompletedAt, now);
        }

        public Color ResolveCardColor(DateTime createdAt, DateTime? completedAt, DateTime now)
        {
            if (completedAt == null)
            {
                return Color.LightGray;
            }

            var totalWindow = (completedAt.Value - createdAt).TotalMilliseconds;
            if (totalWindow <= 0)
            {
                return Color.LightGray;
            }

            var elapsed = (now - createdAt).TotalMilliseconds;
            if (elapsed < 0)
            {
                elapsed = 0;
            }

            var ratio = elapsed / totalWindow;
            if (ratio < 0.6)
            {
                return Color.LightGray;
            }

            if (ratio < 1.0)
            {
                return Color.Khaki;
            }

            return Color.IndianRed;
        }
    }
}
