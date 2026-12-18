namespace DeliveryApp.Models
{
    public class Address
    {
        public string City { get; private set; }
        public string Street { get; private set; }
        public string House { get; private set; }
        public string Apartment { get; private set; }

        public Address(string city, string street, string house, string apartment)
        {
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