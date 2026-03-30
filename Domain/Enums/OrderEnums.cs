namespace KDSSample.Domain
{
    public enum OrderSource
    {
        Frontend,
        Backend
    }

    public enum OrderType
    {
        DineIn,
        Takeout
    }

    public enum OrderStatus
    {
        InProgress,
        Completed
    }

    public enum ItemStatus
    {
        Pending,
        Done,
        Printed,
        Deleted
    }
}
