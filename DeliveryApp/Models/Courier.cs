using System;
using System.Text.Json.Serialization;

namespace DeliveryApp.Models
{
    public class Courier : Person
    {
        public string VehicleType { get; private set; }
        public bool IsAvailable { get; private set; }

        public Courier(int id, string name, string phone, string vehicleType)
            : base(id, name, phone)
        {
            if (string.IsNullOrWhiteSpace(vehicleType))
                throw new ArgumentException("Тип транспорта не может быть пустым.");

            VehicleType = vehicleType;
            IsAvailable = true;
        }

        [JsonConstructor]
        public Courier(int id, string name, string phone, string vehicleType, bool isAvailable)
            : base(id, name, phone)
        {
            if (string.IsNullOrWhiteSpace(vehicleType))
                throw new ArgumentException("Тип транспорта не может быть пустым.");

            VehicleType = vehicleType;
            IsAvailable = isAvailable;
        }

        public void SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
        }

        public override string GetRole()
        {
            return "Курьер";
        }
    }
}