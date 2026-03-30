using System.Collections.Generic;

namespace KDSSample.Application.DTOs
{
    public class OrderDetailDto
    {
        public string OrderId { get; set; }

        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}