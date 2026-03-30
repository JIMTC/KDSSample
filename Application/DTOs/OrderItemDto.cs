using KDSSample.Domain;

namespace KDSSample.Application.DTOs
{
    public class OrderItemDto
    {
        public string ProductName { get; set; }

        public string Modifiers { get; set; }

        public int Quantity { get; set; }

        public ItemStatus ItemStatus { get; set; }

        public bool IsPrintableDone { get; set; }
    }
}