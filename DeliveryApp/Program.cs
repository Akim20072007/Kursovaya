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
            Console.WriteLine("Введите help для списка команд.");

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
                {
                    Console.WriteLine("Введите help для списка команд.");
                    continue;
                }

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
                            ShowOrdersList(service.Orders);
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
                        case "filter-status":
                            FilterByStatus(service);
                            break;
                        case "filter-courier":
                            FilterByCourier(service);
                            break;
                        case "filter-tariff":
                            FilterByTariff(service);
                            break;
                        case "search-name":
                            SearchByName(service);
                            break;
                        case "search-address":
                            SearchByAddress(service);
                            break;
                        case "sort-cost-asc":
                            ShowOrdersList(service.SortByCost(true));
                            break;
                        case "sort-cost-desc":
                            ShowOrdersList(service.SortByCost(false));
                            break;
                        case "sort-date-asc":
                            ShowOrdersListWithDate(service.SortByDate(true));
                            break;
                        case "sort-date-desc":
                            ShowOrdersListWithDate(service.SortByDate(false));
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
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Ввод отменён.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            if (value.Length <= maxLength)
                return value;
            return value.Substring(0, maxLength);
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
            Console.WriteLine("  filter-status - фильтр заказов по статусу");
            Console.WriteLine("  filter-courier - фильтр заказов по курьеру");
            Console.WriteLine("  filter-tariff - фильтр заказов по тарифу");
            Console.WriteLine("  search-name - поиск по имени отправителя/получателя");
            Console.WriteLine("  search-address - поиск по адресу");
            Console.WriteLine("  sort-cost-asc - сортировка по стоимости (по возрастанию)");
            Console.WriteLine("  sort-cost-desc - сортировка по стоимости (по убыванию)");
            Console.WriteLine("  sort-date-asc - сортировка по дате (по возрастанию)");
            Console.WriteLine("  sort-date-desc - сортировка по дате (по убыванию)");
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
                    pricingName = "express";
                    break;
                case "oversized":
                    pricing = new OversizedPricing();
                    pricingName = "oversized";
                    break;
                default:
                    pricing = new StandardPricing();
                    pricingName = "standard";
                    break;
            }

            service.CalculateDeliveryCost(order.Id, pricing, pricingName);

            Console.WriteLine($"Заказ зарегистрирован. Id: {order.Id}, стоимость доставки: {order.DeliveryCost:F2} руб.");
            JsonStorage.SaveData(service, StateFilePath);
        }

        static void ShowOrdersList(IReadOnlyList<Order> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Отправитель",-12} | {"Получатель",-12} | {"Статус",-10} | {"Курьер",-12} | {"Стоимость",9} | {"Тариф",-9}");
            Console.WriteLine(new string('-', 85));

            foreach (Order order in orders)
            {
                string courierName = order.Courier == null ? "-" : Truncate(order.Courier.Name, 12);
                string senderName = Truncate(order.Sender.Name, 12);
                string receiverName = Truncate(order.Receiver.Name, 12);

                Console.WriteLine($"{order.Id,-4} | {senderName,-12} | {receiverName,-12} | {order.Status,-10} | {courierName,-12} | {order.DeliveryCost,9:F2} | {order.PricingType,-9}");
            }
        }

        static void ShowOrdersListWithDate(IReadOnlyList<Order> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Отправитель",-12} | {"Получатель",-12} | {"Статус",-10} | {"Стоимость",9} | {"Тариф",-9} | {"Дата",-12}");
            Console.WriteLine(new string('-', 85));

            foreach (Order order in orders)
            {
                string senderName = Truncate(order.Sender.Name, 12);
                string receiverName = Truncate(order.Receiver.Name, 12);
                string dateStr = order.CreatedAt.ToString("dd.MM.yy HH:mm");

                Console.WriteLine($"{order.Id,-4} | {senderName,-12} | {receiverName,-12} | {order.Status,-10} | {order.DeliveryCost,9:F2} | {order.PricingType,-9} | {dateStr,-12}");
            }
        }

        static void ShowOrdersListWithRoute(IReadOnlyList<Order> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Отправитель",-12} | {"Получатель",-12} | {"Статус",-10} | {"Стоимость",9} | {"Тариф",-9} | Маршрут");
            Console.WriteLine(new string('-', 85));

            foreach (Order order in orders)
            {
                string senderName = Truncate(order.Sender.Name, 12);
                string receiverName = Truncate(order.Receiver.Name, 12);
                string route = $"{Truncate(order.PickupAddress.City, 8)} -> {Truncate(order.DeliveryAddress.City, 8)}";

                Console.WriteLine($"{order.Id,-4} | {senderName,-12} | {receiverName,-12} | {order.Status,-10} | {order.DeliveryCost,9:F2} | {order.PricingType,-9} | {route}");
            }
        }

        static void ShowCouriers(DeliveryService service)
        {
            if (service.Couriers.Count == 0)
            {
                Console.WriteLine("Курьеров нет.");
                return;
            }

            Console.WriteLine($"{"Id",-4} | {"Имя",-15} | {"Телефон",-12} | {"Транспорт",-15} | {"Доступен",-8}");
            Console.WriteLine(new string('-', 70));

            foreach (Courier courier in service.Couriers)
            {
                string name = Truncate(courier.Name, 15);
                string phone = Truncate(courier.Phone, 12);
                string vehicle = Truncate(courier.VehicleType, 15);
                string available = courier.IsAvailable ? "да" : "нет";

                Console.WriteLine($"{courier.Id,-4} | {name,-15} | {phone,-12} | {vehicle,-15} | {available,-8}");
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
            OrderStatus status = InputHelper.ReadStatus("Введите новый статус (Created/Assigned/PickedUp/InTransit/Delivered/Cancelled): ");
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
            Console.WriteLine($"{"Дата",-18} | {"Статус",-10} | Комментарий");
            Console.WriteLine(new string('-', 70));

            foreach (OrderHistoryEntry entry in order.History)
            {
                string comment = Truncate(entry.Comment, 40);
                Console.WriteLine($"{entry.ChangedAt,-18:dd.MM.yyyy HH:mm} | {entry.Status,-10} | {comment}");
            }
        }

        static void FilterByStatus(DeliveryService service)
        {
            OrderStatus status = InputHelper.ReadStatus("Введите статус для фильтрации (Created/Assigned/PickedUp/InTransit/Delivered/Cancelled): ");
            ShowOrdersList(service.FilterByStatus(status));
        }

        static void FilterByCourier(DeliveryService service)
        {
            int courierId = InputHelper.ReadPositiveInt("Введите Id курьера: ");
            ShowOrdersList(service.FilterByCourier(courierId));
        }

        static void FilterByTariff(DeliveryService service)
        {
            string tariff = InputHelper.ReadNonEmptyString("Введите тариф (standard/express/oversized): ");
            ShowOrdersList(service.FilterByTariff(tariff));
        }

        static void SearchByName(DeliveryService service)
        {
            string query = InputHelper.ReadNonEmptyString("Введите часть имени отправителя или получателя: ");
            ShowOrdersList(service.SearchByPersonName(query));
        }

        static void SearchByAddress(DeliveryService service)
        {
            string query = InputHelper.ReadNonEmptyString("Введите часть адреса (город/улица): ");
            ShowOrdersListWithRoute(service.SearchByAddress(query));
        }
    }
}