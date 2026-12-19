using System;
using System.Text.Json.Serialization;

namespace DeliveryApp.Models
{
    public class OrderHistoryEntry
    {
        public DateTime ChangedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public string Comment { get; private set; }

        [JsonConstructor]
        public OrderHistoryEntry(DateTime changedAt, OrderStatus status, string comment)
        {
            ChangedAt = changedAt;
            Status = status;
            Comment = comment;
        }

        public OrderHistoryEntry(OrderStatus status, string comment)
        {
            ChangedAt = DateTime.Now;
            Status = status;
            Comment = comment;
        }
    }
}