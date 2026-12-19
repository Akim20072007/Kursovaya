namespace DeliveryApp.Services
{
    public class ExpressPricing : DeliveryPricing
    {
        public override decimal CalculateCost(double weight, double distance)
        {
            Validate(weight, distance);

            decimal baseRate = 250m;
            decimal perKm = 15m;
            decimal perKg = 30m;

            return baseRate + (decimal)distance * perKm + (decimal)weight * perKg;
        }
    }
}