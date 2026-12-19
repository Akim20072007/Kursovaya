using System;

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

            decimal cost = baseRate + (decimal)distance * perKm + (decimal)weight * perKg;
            return Math.Round(cost, 2);
        }
    }
}