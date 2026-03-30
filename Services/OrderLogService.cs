using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using KDSSample.Domain.Entities;

namespace KDSSample.Services
{
    /// <summary>前台 Print 動作的 LOG 紀錄服務，寫入 orders.log</summary>
    public class OrderLogService
    {
        private readonly string _logPath;

        public OrderLogService()
        {
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orders.log");
        }

        /// <summary>記錄某張訂單中哪些品項被 Print（由 Done 變 Printed）</summary>
        public void LogPrint(Order order, IList<int> printedIndices)
        {
            if (order == null || printedIndices == null || printedIndices.Count == 0)
            {
                return;
            }

            var itemNames = printedIndices
                .Where(i => i >= 0 && i < order.Items.Count)
                .Select(i => order.Items[i].ProductName);

            var line = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] PRINT | Order: {1} | Items: {2}",
                DateTime.Now, order.OrderId, string.Join(", ", itemNames));

            try
            {
                File.AppendAllText(_logPath, line + Environment.NewLine);
            }
            catch
            {
                // 寫 LOG 失敗不影響主流程
            }
        }

        public void LogPrint(string orderId, IEnumerable<string> itemNames)
        {
            if (string.IsNullOrWhiteSpace(orderId) || itemNames == null)
            {
                return;
            }

            var names = itemNames.Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
            if (names.Count == 0)
            {
                return;
            }

            var line = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] PRINT | Order: {1} | Items: {2}",
                DateTime.Now, orderId, string.Join(", ", names));

            try
            {
                File.AppendAllText(_logPath, line + Environment.NewLine);
            }
            catch
            {
                // 寫 LOG 失敗不影響主流程
            }
        }
    }
}
