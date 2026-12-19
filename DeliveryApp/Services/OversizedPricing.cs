using System;

namespace DeliveryApp.Services
{
    public class OversizedPricing : DeliveryPricing
    {
        public override decimal CalculateCost(double weight, double distance)
        {
            Validate(weight, distance);

            decimal baseRate = 150m;
            decimal perKm = 12m;
            decimal perKg = 25m;

            decimal cost = baseRate + (decimal)distance * perKm + (decimal)weight * perKg;

            if (weight > 10)
                cost += 500m;

            return Math.Round(cost, 2);
        }
    }
}