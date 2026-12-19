using System;

namespace DeliveryApp.Models
{
    public abstract class Person
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Phone { get; private set; }

        protected Person(int id, string name, string phone)
        {
            if (id <= 0)
                throw new ArgumentException("Id должен быть положительным числом.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Телефон не может быть пустым.");

            Id = id;
            Name = name;
            Phone = phone;
        }

        public abstract string GetRole();
    }
}