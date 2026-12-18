namespace DeliveryApp.Models
{
    public abstract class Person
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Phone { get; private set; }

        protected Person(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }

        public abstract string GetRole();
    }
}