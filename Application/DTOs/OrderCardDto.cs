using System;
using System.Collections.Generic;
using KDSSample.Domain;

namespace KDSSample.Application.DTOs
{
    public class OrderCardDto
    {
        public string OrderId { get; set; }

        public OrderType OrderType { get; set; }

        public OrderStatus Status { get; set; }

        public string Zone { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
        public int SuggestedTime { get; set; }

        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}