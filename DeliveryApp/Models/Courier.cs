namespace DeliveryApp.Models
{
    public class Courier : Person
    {
        public string VehicleType { get; private set; }
        public bool IsAvailable { get; private set; }

        public Courier(int id, string name, string phone, string vehicleType)
            : base(id, name, phone)
        {
            VehicleType = vehicleType;
            IsAvailable = true;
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