using System;
using System.Text.Json.Serialization;

namespace DeliveryApp.Models
{
    public class Address
    {
        public string City { get; private set; }
        public string Street { get; private set; }
        public string House { get; private set; }
        public string Apartment { get; private set; }

        [JsonConstructor]
        public Address(string city, string street, string house, string apartment)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Город не может быть пустым.");
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Улица не может быть пустой.");
            if (string.IsNullOrWhiteSpace(house))
                throw new ArgumentException("Дом не может быть пустым.");

            City = city;
            Street = street;
            House = house;
            Apartment = apartment;
        }

        public string GetFullAddress()
        {
            string apartmentPart = string.IsNullOrWhiteSpace(Apartment) ? "" : $", кв. {Apartment}";
            return $"{City}, ул. {Street}, д. {House}{apartmentPart}";
        }
    }
}