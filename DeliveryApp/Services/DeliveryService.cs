using System;
using System.Collections.Generic;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public class DeliveryService
    {
        private readonly List<Order> _orders = new List<Order>();
        private readonly List<Courier> _couriers = new List<Courier>();

        private int _nextOrderId = 1;
        private int _nextCourierId = 1;
        private int _nextPersonId = 1;

        public IReadOnlyList<Order> Orders => _orders.AsReadOnly();
        public IReadOnlyList<Courier> Couriers => _couriers.AsReadOnly();

        public Sender CreateSender(string name, string phone)
        {
            Sender sender = new Sender(_nextPersonId, name, phone);
            _nextPersonId++;
            return sender;
        }

        public Receiver CreateReceiver(string name, string phone)
        {
            Receiver receiver = new Receiver(_nextPersonId, name, phone);
            _nextPersonId++;
            return receiver;
        }

        public Courier AddCourier(string name, string phone, string vehicleType)
        {
            Courier courier = new Courier(_nextCourierId, name, phone, vehicleType);
            _nextCourierId++;
            _couriers.Add(courier);
            return courier;
        }

        public Order RegisterOrder(Sender sender, Receiver receiver,
                                   Address pickupAddress, Address deliveryAddress,
                                   double weight, double distance)
        {
            Order order = new Order(_nextOrderId, sender, receiver, pickupAddress, deliveryAddress, weight, distance);
            _nextOrderId++;
            _orders.Add(order);
            return order;
        }

        public Order? GetOrderById(int id)
        {
            foreach (Order order in _orders)
            {
                if (order.Id == id)
                    return order;
            }
            return null;
        }

        public Courier? GetCourierById(int id)
        {
            foreach (Courier courier in _couriers)
            {
                if (courier.Id == id)
                    return courier;
            }
            return null;
        }

        public bool AssignCourier(int orderId, int courierId)
        {
            Order? order = GetOrderById(orderId);
            Courier? courier = GetCourierById(courierId);

            if (order == null || courier == null)
                return false;

            return order.AssignCourier(courier);
        }

        public bool ChangeOrderStatus(int orderId, OrderStatus newStatus, string comment)
        {
            Order? order = GetOrderById(orderId);
            if (order == null)
                return false;

            return order.ChangeStatus(newStatus, comment);
        }

        public void CalculateDeliveryCost(int orderId, DeliveryPricing pricing, string pricingType)
        {
            Order? order = GetOrderById(orderId);
            if (order == null)
                throw new ArgumentException("Заказ с таким Id не найден.");
            if (pricing == null)
                throw new ArgumentNullException(nameof(pricing));

            decimal cost = pricing.CalculateCost(order.Weight, order.Distance);
            order.SetDeliveryCost(cost, pricingType);
        }

        public IReadOnlyList<OrderHistoryEntry> GetOrderHistory(int orderId)
        {
            Order? order = GetOrderById(orderId);
            if (order == null)
                throw new ArgumentException("Заказ с таким Id не найден.");

            return order.History.AsReadOnly();
        }

        public List<Order> FilterByStatus(OrderStatus status)
        {
            List<Order> result = new List<Order>();
            foreach (Order order in _orders)
            {
                if (order.Status == status)
                    result.Add(order);
            }
            return result;
        }

        public List<Order> FilterByCourier(int courierId)
        {
            List<Order> result = new List<Order>();
            foreach (Order order in _orders)
            {
                if (order.Courier != null && order.Courier.Id == courierId)
                    result.Add(order);
            }
            return result;
        }

        public List<Order> FilterByTariff(string tariff)
        {
            List<Order> result = new List<Order>();
            if (string.IsNullOrWhiteSpace(tariff))
                return result;

            string query = tariff.ToLowerInvariant();
            foreach (Order order in _orders)
            {
                if (order.PricingType.ToLowerInvariant() == query)
                    result.Add(order);
            }
            return result;
        }

        public List<Order> SearchByPersonName(string query)
        {
            List<Order> result = new List<Order>();
            if (string.IsNullOrWhiteSpace(query))
                return result;

            string lower = query.ToLowerInvariant();
            foreach (Order order in _orders)
            {
                string senderName = order.Sender.Name.ToLowerInvariant();
                string receiverName = order.Receiver.Name.ToLowerInvariant();
                if (senderName.Contains(lower) || receiverName.Contains(lower))
                    result.Add(order);
            }
            return result;
        }

        public List<Order> SearchByAddress(string query)
        {
            List<Order> result = new List<Order>();
            if (string.IsNullOrWhiteSpace(query))
                return result;

            string lower = query.ToLowerInvariant();
            foreach (Order order in _orders)
            {
                string pickup = order.PickupAddress.GetFullAddress().ToLowerInvariant();
                string delivery = order.DeliveryAddress.GetFullAddress().ToLowerInvariant();
                if (pickup.Contains(lower) || delivery.Contains(lower))
                    result.Add(order);
            }
            return result;
        }

        public List<Order> SortByCost(bool ascending)
        {
            List<Order> result = new List<Order>(_orders);
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = 0; j < result.Count - i - 1; j++)
                {
                    bool swap = ascending
                        ? result[j].DeliveryCost > result[j + 1].DeliveryCost
                        : result[j].DeliveryCost < result[j + 1].DeliveryCost;

                    if (swap)
                    {
                        Order temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }
            return result;
        }

        public List<Order> SortByDate(bool ascending)
        {
            List<Order> result = new List<Order>(_orders);
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = 0; j < result.Count - i - 1; j++)
                {
                    bool swap = ascending
                        ? result[j].CreatedAt > result[j + 1].CreatedAt
                        : result[j].CreatedAt < result[j + 1].CreatedAt;

                    if (swap)
                    {
                        Order temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }
            return result;
        }

        public void LoadData(List<Order> orders, List<Courier> couriers)
        {
            _orders.Clear();
            _couriers.Clear();

            if (couriers != null)
                _couriers.AddRange(couriers);

            if (orders != null)
                _orders.AddRange(orders);

            RecalculateNextIds();
            SynchronizeCourierReferences();
        }

        private void RecalculateNextIds()
        {
            _nextOrderId = 1;
            _nextPersonId = 1;

            foreach (Order order in _orders)
            {
                if (order.Id >= _nextOrderId)
                    _nextOrderId = order.Id + 1;
                if (order.Sender.Id >= _nextPersonId)
                    _nextPersonId = order.Sender.Id + 1;
                if (order.Receiver.Id >= _nextPersonId)
                    _nextPersonId = order.Receiver.Id + 1;
            }

            _nextCourierId = 1;
            foreach (Courier courier in _couriers)
            {
                if (courier.Id >= _nextCourierId)
                    _nextCourierId = courier.Id + 1;
            }
        }

        public void SynchronizeCourierReferences()
        {
            foreach (Order order in _orders)
            {
                if (order.Courier != null)
                {
                    Courier? actual = GetCourierById(order.Courier.Id);
                    order.AttachCourier(actual);
                }
            }
        }
    }
}