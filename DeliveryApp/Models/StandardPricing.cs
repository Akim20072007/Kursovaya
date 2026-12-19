namespace DeliveryApp.Services
{
    public class StandardPricing : DeliveryPricing
    {
        public override decimal CalculateCost(double weight, double distance)
        {
            Validate(weight, distance);

            decimal baseRate = 100m;
            decimal perKm = 10m;
            decimal perKg = 20m;

            return baseRate + (decimal)distance * perKm + (decimal)weight * perKg;
        }
    }
}