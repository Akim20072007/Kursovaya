using System;

namespace DeliveryApp.Models
{
    public class OrderHistoryEntry
    {
        public DateTime ChangedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public string Comment { get; private set; }

        public OrderHistoryEntry(OrderStatus status, string comment)
        {
            ChangedAt = DateTime.Now;
            Status = status;
            Comment = comment;
        }
    }
}