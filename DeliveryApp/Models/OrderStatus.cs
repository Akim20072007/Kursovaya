namespace DeliveryApp.Models
{
    public enum OrderStatus
    {
        Created,
        Assigned,
        PickedUp,
        InTransit,
        Delivered,
        Cancelled
    }
}