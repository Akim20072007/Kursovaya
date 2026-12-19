using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DeliveryApp.Models
{
    public class Order
    {
        public int Id { get; private set; }
        public Sender Sender { get; private set; }
        public Receiver Receiver { get; private set; }
        public Address PickupAddress { get; private set; }
        public Address DeliveryAddress { get; private set; }
        public Courier? Courier { get; private set; }
        public OrderStatus Status { get; private set; }
        public double Weight { get; private set; }
        public double Distance { get; private set; }
        public decimal DeliveryCost { get; private set; }
        public string PricingType { get; private set; } = "";
        public DateTime CreatedAt { get; private set; }
        public List<OrderHistoryEntry> History { get; private set; } = new List<OrderHistoryEntry>();

        public Order(int id, Sender sender, Receiver receiver,
                     Address pickupAddress, Address deliveryAddress,
                     double weight, double distance)
        {
            if (id <= 0)
                throw new ArgumentException("Id заказа должен быть положительным.");
            if (sender == null)
                throw new ArgumentNullException(nameof(sender));
            if (receiver == null)
                throw new ArgumentNullException(nameof(receiver));
            if (pickupAddress == null)
                throw new ArgumentNullException(nameof(pickupAddress));
            if (deliveryAddress == null)
                throw new ArgumentNullException(nameof(deliveryAddress));
            if (weight <= 0)
                throw new ArgumentException("Вес должен быть больше нуля.");
            if (distance <= 0)
                throw new ArgumentException("Расстояние должно быть больше нуля.");

            Id = id;
            Sender = sender;
            Receiver = receiver;
            PickupAddress = pickupAddress;
            DeliveryAddress = deliveryAddress;
            Weight = weight;
            Distance = distance;
            Status = OrderStatus.Created;
            CreatedAt = DateTime.Now;
            DeliveryCost = 0m;

            History.Add(new OrderHistoryEntry(OrderStatus.Created, "Заказ создан"));
        }

        [JsonConstructor]
        public Order(int id, Sender sender, Receiver receiver,
                     Address pickupAddress, Address deliveryAddress,
                     Courier? courier, OrderStatus status,
                     double weight, double distance,
                     decimal deliveryCost, string pricingType,
                     DateTime createdAt, List<OrderHistoryEntry>? history)
        {
            Id = id;
            Sender = sender;
            Receiver = receiver;
            PickupAddress = pickupAddress;
            DeliveryAddress = deliveryAddress;
            Courier = courier;
            Status = status;
            Weight = weight;
            Distance = distance;
            DeliveryCost = deliveryCost;
            PricingType = pricingType ?? "";
            CreatedAt = createdAt;
            History = history ?? new List<OrderHistoryEntry>();
        }

        public bool AssignCourier(Courier courier)
        {
            if (courier == null)
                throw new ArgumentNullException(nameof(courier));

            if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
                return false;

            if (Courier == courier)
                return true;

            if (!courier.IsAvailable)
                return false;

            if (Courier != null)
                Courier.SetAvailability(true);

            Courier = courier;
            courier.SetAvailability(false);
            ChangeStatus(OrderStatus.Assigned, $"Курьер назначен: {courier.Name}");
            return true;
        }

        public bool ChangeStatus(OrderStatus newStatus, string comment)
        {
            if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
                return false;

            Status = newStatus;
            History.Add(new OrderHistoryEntry(newStatus, comment));

            if ((newStatus == OrderStatus.Delivered || newStatus == OrderStatus.Cancelled) && Courier != null)
            {
                Courier.SetAvailability(true);
            }

            return true;
        }

        public void SetDeliveryCost(decimal cost, string pricingType)
        {
            if (cost < 0)
                throw new ArgumentException("Стоимость доставки не может быть отрицательной.");
            if (string.IsNullOrWhiteSpace(pricingType))
                throw new ArgumentException("Тип тарифа не может быть пустым.");

            DeliveryCost = cost;
            PricingType = pricingType;
        }

        public void AttachCourier(Courier? courier)
        {
            Courier = courier;
        }
    }
}