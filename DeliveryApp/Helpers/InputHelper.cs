using System;
using System.Globalization;
using DeliveryApp.Models;

namespace DeliveryApp.Helpers
{
    public static class InputHelper
    {
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new OperationCanceledException("Ввод отменён.");
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Ошибка: значение не может быть пустым.");
            }
        }

        public static string ReadStringAllowEmpty(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                throw new OperationCanceledException("Ввод отменён.");
            return input.Trim();
        }

        public static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new OperationCanceledException("Ввод отменён.");
                if (int.TryParse(input.Trim(), out int value) && value > 0)
                    return value;
                Console.WriteLine("Ошибка: введите положительное целое число.");
            }
        }

        public static double ReadPositiveDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new OperationCanceledException("Ввод отменён.");

                string normalized = input.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value > 0)
                    return value;
                Console.WriteLine("Ошибка: введите положительное число.");
            }
        }

        public static OrderStatus ReadStatus(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new OperationCanceledException("Ввод отменён.");

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: статус не может быть пустым.");
                    continue;
                }

                string trimmed = input.Trim();
                if (int.TryParse(trimmed, out _))
                {
                    Console.WriteLine("Ошибка: введите название статуса, а не число.");
                    continue;
                }

                if (Enum.TryParse<OrderStatus>(trimmed, true, out OrderStatus status) && Enum.IsDefined(typeof(OrderStatus), status))
                    return status;

                Console.WriteLine("Ошибка: неизвестный статус. Доступны: Created (создан), Assigned (назначен курьер), PickedUp (забран), InTransit (в пути), Delivered (доставлен), Cancelled (отменён).");
            }
        }

        public static string ReadTariff(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new OperationCanceledException("Ввод отменён.");

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: тариф не может быть пустым.");
                    continue;
                }

                string trimmed = input.Trim().ToLowerInvariant();
                if (trimmed == "standard" || trimmed == "express" || trimmed == "oversized")
                    return trimmed;

                Console.WriteLine("Ошибка: доступны тарифы standard, express, oversized.");
            }
        }
    }
}