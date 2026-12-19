using System.Text.Json.Serialization;

namespace DeliveryApp.Models
{
    public class Sender : Person
    {
        [JsonConstructor]
        public Sender(int id, string name, string phone) : base(id, name, phone)
        {
        }

        public override string GetRole()
        {
            return "Отправитель";
        }
    }
}