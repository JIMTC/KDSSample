using KDSSample.Domain;

namespace KDSSample.Domain.Entities
{
    public class Product
    {
        public string ProductName { get; set; }

        public string Modifiers { get; set; }

        public int Quantity { get; set; } = 1;

        public ItemStatus ItemStatus { get; set; } = ItemStatus.Pending;

        public bool IsPrintableDone => ItemStatus == ItemStatus.Done;

        public bool IsDeleted => ItemStatus == ItemStatus.Deleted;
    }
}
