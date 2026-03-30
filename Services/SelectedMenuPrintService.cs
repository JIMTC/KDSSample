using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using KDSSample.Application.DTOs;

namespace KDSSample.Services
{
    public class SelectedMenuPrintService
    {
        private const string PrinterNameSettingKey = "ticketPrinterName";
        private const string EnablePrintingSettingKey = "enablePrinting";

        public void PrintSelectedItems(string orderId, IEnumerable<OrderItemDto> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException("items");
            }

            var selectedItems = items
                .Where(item => item != null)
                .ToList();

            if (selectedItems.Count == 0)
            {
                throw new InvalidOperationException("沒有可列印的品項。");
            }

            var lines = BuildLines(orderId, selectedItems);

            var enablePrintingValue = ConfigurationManager.AppSettings[EnablePrintingSettingKey];
            var isPrintingEnabled = string.IsNullOrWhiteSpace(enablePrintingValue)
                || string.Equals(enablePrintingValue.Trim(), "true", StringComparison.OrdinalIgnoreCase);

            if (!isPrintingEnabled)
            {
                return;
            }

            var lineIndex = 0;

            using (var printDocument = new PrintDocument())
            {
                var configuredPrinterName = ConfigurationManager.AppSettings[PrinterNameSettingKey];
                if (!string.IsNullOrWhiteSpace(configuredPrinterName))
                {
                    printDocument.PrinterSettings.PrinterName = configuredPrinterName.Trim();
                }

                if (!printDocument.PrinterSettings.IsValid)
                {
                    throw new InvalidOperationException("找不到可用印表機，請檢查 ticketPrinterName 設定或系統預設印表機。");
                }

                printDocument.DocumentName = string.IsNullOrWhiteSpace(orderId)
                    ? "KDS Ticket"
                    : string.Format("KDS Ticket - {0}", orderId);

                // Thermal printer defaults can introduce large logical margins.
                // Force zero margins and compensate hard margins manually.
                printDocument.OriginAtMargins = false;
                printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                printDocument.PrintController = new StandardPrintController();
                printDocument.PrintPage += (sender, e) =>
                {
                    using (var titleFont = new Font("Microsoft JhengHei", 10f, FontStyle.Bold))
                    using (var bodyFont = new Font("Microsoft JhengHei", 8.5f, FontStyle.Regular))
                    {
                        var clip = e.Graphics.VisibleClipBounds;
                        var pageLeft = clip.Left;
                        var pageTop = clip.Top;
                        var pageWidth = Math.Max(20f, clip.Width);
                        var pageBottom = clip.Bottom;

                        const float leftPadding = 6f;
                        const float rightPadding = 10f;
                        const float topPadding = 4f;
                        const float titleNudgeLeft = 35f;
                        var contentLeft = pageLeft + leftPadding;
                        var contentWidth = Math.Max(20f, pageWidth - leftPadding - rightPadding);
                        var y = pageTop + topPadding;

                        while (lineIndex < lines.Count)
                        {
                            var currentFont = lineIndex == 0 ? titleFont : bodyFont;
                            var lineHeight = currentFont.GetHeight(e.Graphics) + 2f;
                            var line = lines[lineIndex];
                            var wrappedLines = WrapLineToWidth(e.Graphics, line, currentFont, contentWidth);
                            foreach (var wrapped in wrappedLines)
                            {
                                if (y + lineHeight > pageBottom)
                                {
                                    e.HasMorePages = true;
                                    return;
                                }

                                if (lineIndex == 0)
                                {
                                    var textWidth = e.Graphics.MeasureString(wrapped, currentFont).Width;
                                    var centeredX = contentLeft + (contentWidth - textWidth) / 2f - titleNudgeLeft;
                                    var x = Math.Max(contentLeft, centeredX);
                                    e.Graphics.DrawString(wrapped, currentFont, Brushes.Black, x, y);
                                }
                                else
                                {
                                    e.Graphics.DrawString(wrapped, currentFont, Brushes.Black, contentLeft, y);
                                }

                                y += lineHeight;
                            }

                            lineIndex++;
                        }
                    }

                    e.HasMorePages = false;
                };

                printDocument.Print();
            }
        }

        private static IList<string> WrapLineToWidth(Graphics graphics, string line, Font font, float maxWidth)
        {
            if (string.IsNullOrEmpty(line))
            {
                return new List<string> { string.Empty };
            }

            if (graphics.MeasureString(line, font).Width <= maxWidth)
            {
                return new List<string> { line };
            }

            var result = new List<string>();
            var start = 0;
            while (start < line.Length)
            {
                var length = 1;
                var bestLength = 1;

                while (start + length <= line.Length)
                {
                    var candidate = line.Substring(start, length);
                    if (graphics.MeasureString(candidate, font).Width > maxWidth)
                    {
                        break;
                    }

                    bestLength = length;
                    length++;
                }

                result.Add(line.Substring(start, bestLength));
                start += bestLength;
            }

            return result;
        }

        private static List<string> BuildLines(string orderId, IList<OrderItemDto> items)
        {
            var lines = new List<string>
            {
                "KDS Selected Menu",
                string.Format("Order: {0}", string.IsNullOrWhiteSpace(orderId) ? "N/A" : orderId),
                string.Format("Time: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now),
                "--------------------------------"
            };

            foreach (var item in items)
            {
                var qty = item.Quantity > 0 ? item.Quantity : 1;
                lines.Add(string.Format("x{0} {1}", qty, item.ProductName));

                if (!string.IsNullOrWhiteSpace(item.Modifiers))
                {
                    lines.Add(string.Format("  + {0}", item.Modifiers));
                }
            }

            lines.Add("--------------------------------");
            lines.Add("Printed by KDSSample");
            return lines;
        }
    }
}