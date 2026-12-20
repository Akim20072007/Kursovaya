using System;
using System.Collections.Generic;
using DeliveryApp.Data;
using DeliveryApp.Helpers;
using DeliveryApp.Models;
using DeliveryApp.Services;

namespace DeliveryApp
{
    class Program
    {
        private const string StateFilePath = "data/state.json";

        static void Main(string[] args)
        {
            Console.WriteLine("Система управления доставкой заказов запущена.");

            DeliveryService service = new DeliveryService();
            JsonStorage.LoadData(service, StateFilePath);

            while (true)
            {
                Console.WriteLine();
                Console.Write("> ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    JsonStorage.SaveData(service, StateFilePath);
                    Console.WriteLine("Завершение работы.");
                    return;
                }

                string command = input.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(command))
                    continue;

                try
                {
                    switch (command)
                    {
                        case "help":
                            ShowHelp();
                            break;
                        case "add-courier":
                            AddCourier(service);
                            break;
                        case "add-order":
                            AddOrder(service);
                            break;
                        case "list-orders":
                            ShowOrders(service);
                            break;
                        case "list-couriers":
                            ShowCouriers(service);
                            break;
                        case "assign-courier":
                            AssignCourier(service);
                            break;
                        case "status":
                            ChangeStatus(service);
                            break;
                        case "history":
                            ShowHistory(service);
                            break;
                        case "save":
                            JsonStorage.SaveData(service, StateFilePath);
                            Console.WriteLine("Данные сохранены.");
                            break;
                        case "exit":
                            JsonStorage.SaveData(service, StateFilePath);
                            Console.WriteLine("Завершение работы.");
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда. Введите help.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help - показать справку");
            Console.WriteLine("  add-courier - добавить курьера");
            Console.WriteLine("  add-order - зарегистрировать заказ");
            Console.WriteLine("  list-orders - список заказов");
            Console.WriteLine("  list-couriers - список курьеров");
            Console.WriteLine("  assign-courier - назначить курьера на заказ");
            Console.WriteLine("  status - изменить статус заказа");
            Console.WriteLine("  history - история перемещения заказа");
            Console.WriteLine("  save - сохранить данные");
            Console.WriteLine("  exit - выход");
        }

        static void AddCourier(DeliveryService service)
        {
            string name = InputHelper.ReadNonEmptyString("Введите имя курьера: ");
            string phone = InputHelper.ReadNonEmptyString("Введите телефон курьера: ");
            string vehicle = InputHelper.ReadNonEmptyString("Введите тип транспорта: ");

            Courier courier = service.AddCourier(name, phone, vehicle);
            Console.WriteLine($"Курьер добавлен. Id: {courier.Id}");
            JsonStorage.SaveData(service, StateFilePath);
        }

        static void AddOrder(DeliveryService service)
        {
            Console.WriteLine("--- Отправитель ---");
            string senderName = InputHelper.ReadNonEmptyString("Имя отправителя: ");
            string senderPhone = InputHelper.ReadNonEmptyString("Телефон отправителя: ");
            Sender sender = service.CreateSender(senderName, senderPhone);

            Console.WriteLine("--- Получатель ---");
            string receiverName = InputHelper.ReadNonEmptyString("Имя получателя: ");
            string receiverPhone = InputHelper.ReadNonEmptyString("Телефон получателя: ");
            Receiver receiver = service.CreateReceiver(receiverName, receiverPhone);

            Console.WriteLine("--- Адрес отправления ---");
            string pickupCity = InputHelper.ReadNonEmptyString("Город: ");
            string pickupStreet = InputHelper.ReadNonEmptyString("Улица: ");
            string pickupHouse = InputHelper.ReadNonEmptyString("Дом: ");
            string pickupApartment = InputHelper.ReadStringAllowEmpty("Квартира (можно пусто): ");
            Address pickupAddress = new Address(pickupCity, pickupStreet, pickupHouse, pickupApartment);

            Console.WriteLine("--- Адрес получения ---");
            string deliveryCity = InputHelper.ReadNonEmptyString("Город: ");
            string deliveryStreet = InputHelper.ReadNonEmptyString("Улица: ");
            string deliveryHouse = InputHelper.ReadNonEmptyString("Дом: ");
            string deliveryApartment = InputHelper.ReadStringAllowEmpty("Квартира (можно пусто): ");
            Address deliveryAddress = new Address(deliveryCity, deliveryStreet, deliveryHouse, deliveryApartment);

            double weight = InputHelper.ReadPositiveDouble("Вес груза (кг): ");
            double distance = InputHelper.ReadPositiveDouble("Расстояние (км): ");

            string tariff = InputHelper.ReadTariff("Выберите тариф (standard/express/oversized): ");

            Order order = service.RegisterOrder(sender, receiver, pickupAddress, deliveryAddress, weight, distance);

            DeliveryPricing pricing;
            string pricingName;
            switch (tariff)
            {
                case "express":
                    pricing = new ExpressPricing();
                    pricingName = "Экспресс";
                    break;
                case "oversized":
                    pricing = new OversizedPricing();
                    pricingName = "Крупногабарит";
                    break;
                default:
                    pricing = new StandardPricing();
                    pricingName = "Стандарт";
                    break;
            }

            service.CalculateDeliveryCost(order.Id, pricing, pricingName);

            Console.WriteLine($"Заказ зарегистрирован. Id: {order.Id}, стоимость доставки: {order.DeliveryCost:F2} руб.");
            JsonStorage.SaveData(service, StateFilePath);
        }

        static void ShowOrders(DeliveryService service)
        {
            if (service.Orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Отправитель",-20} | {"Получатель",-20} | {"Статус",-12} | {"Курьер",-15} | {"Стоимость",10} | {"Тариф",-15}");
            Console.WriteLine(new string('-', 110));

            foreach (Order order in service.Orders)
            {
                string courierName = order.Courier == null ? "-" : order.Courier.Name;
                Console.WriteLine($"{order.Id,-4} | {order.Sender.Name,-20} | {order.Receiver.Name,-20} | {order.Status,-12} | {courierName,-15} | {order.DeliveryCost,10:F2} | {order.PricingType,-15}");
            }
        }

        static void ShowCouriers(DeliveryService service)
        {
            if (service.Couriers.Count == 0)
            {
                Console.WriteLine("Курьеров нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Имя",-20} | {"Телефон",-15} | {"Транспорт",-15} | {"Доступен",-10}");
            Console.WriteLine(new string('-', 80));

            foreach (Courier courier in service.Couriers)
            {
                string available = courier.IsAvailable ? "да" : "нет";
                Console.WriteLine($"{courier.Id,-4} | {courier.Name,-20} | {courier.Phone,-15} | {courier.VehicleType,-15} | {available,-10}");
            }
        }

        static void AssignCourier(DeliveryService service)
        {
            int orderId = InputHelper.ReadPositiveInt("Введите Id заказа: ");
            int courierId = InputHelper.ReadPositiveInt("Введите Id курьера: ");

            bool result = service.AssignCourier(orderId, courierId);
            if (!result)
            {
                Console.WriteLine("Не удалось назначить курьера (заказ/курьер не найден, курьер занят или заказ завершён).");
                return;
            }

            Console.WriteLine("Курьер назначен.");
            JsonStorage.SaveData(service, StateFilePath);
        }

        static void ChangeStatus(DeliveryService service)
        {
            int orderId = InputHelper.ReadPositiveInt("Введите Id заказа: ");
            OrderStatus status = InputHelper.ReadStatus("Введите новый статус: ");
            string comment = InputHelper.ReadStringAllowEmpty("Комментарий (можно пусто): ");

            bool result = service.ChangeOrderStatus(orderId, status, comment);
            if (!result)
            {
                Console.WriteLine("Не удалось изменить статус (заказ не найден или уже завершён).");
                return;
            }

            Console.WriteLine("Статус изменён.");
            JsonStorage.SaveData(service, StateFilePath);
        }

        static void ShowHistory(DeliveryService service)
        {
            int orderId = InputHelper.ReadPositiveInt("Введите Id заказа: ");
            Order? order = service.GetOrderById(orderId);
            if (order == null)
            {
                Console.WriteLine("Заказ с таким Id не найден.");
                return;
            }

            Console.WriteLine($"Заказ №{order.Id} | Тариф: {order.PricingType} | Стоимость: {order.DeliveryCost:F2} руб.");
            Console.WriteLine($"Отправитель: {order.Sender.Name} ({order.Sender.Phone})");
            Console.WriteLine($"Получатель:  {order.Receiver.Name} ({order.Receiver.Phone})");
            Console.WriteLine($"Откуда:      {order.PickupAddress.GetFullAddress()}");
            Console.WriteLine($"Куда:        {order.DeliveryAddress.GetFullAddress()}");
            Console.WriteLine();
            Console.WriteLine($"{"Дата",-20} | {"Статус",-12} | Комментарий");
            Console.WriteLine(new string('-', 70));

            foreach (OrderHistoryEntry entry in order.History)
            {
                Console.WriteLine($"{entry.ChangedAt,-20:dd.MM.yyyy HH:mm:ss} | {entry.Status,-12} | {entry.Comment}");
            }
        }
    }
}