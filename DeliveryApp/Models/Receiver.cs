namespace DeliveryApp.Models
{
    public class Receiver : Person
    {
        public Receiver(int id, string name, string phone) : base(id, name, phone)
        {
        }

        public override string GetRole()
        {
            return "Получатель";
        }
    }
}