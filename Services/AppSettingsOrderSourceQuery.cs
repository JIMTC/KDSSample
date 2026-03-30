using System;
using System.Configuration;
using KDSSample.Application.Ports;
using KDSSample.Domain;

namespace KDSSample.Services
{
    public class AppSettingsOrderSourceQuery : IOrderSourceQuery
    {
        public OrderSource GetOrderSource()
        {
            var raw = ConfigurationManager.AppSettings["orderSource"];
            if (!string.IsNullOrWhiteSpace(raw) &&
                raw.Equals("backend", StringComparison.OrdinalIgnoreCase))
            {
                return OrderSource.Backend;
            }

            return OrderSource.Frontend;
        }
    }
}