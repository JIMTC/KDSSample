using System.Collections.Generic;

namespace KDSSample.Application.DTOs
{
    public class PrintItemsResultDto
    {
        public string OrderId { get; set; }

        public List<int> PrintedIndices { get; set; } = new List<int>();

        public List<string> PrintedItemNames { get; set; } = new List<string>();

        public int PrintedCount => PrintedIndices.Count;
    }
}