using KDSSample.Domain;

namespace KDSSample.Application.Ports
{
    public interface IOrderSourceQuery
    {
        OrderSource GetOrderSource();
    }
}