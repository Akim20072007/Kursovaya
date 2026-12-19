using System;

namespace DeliveryApp.Services
{
    public abstract class DeliveryPricing
    {
        public abstract decimal CalculateCost(double weight, double distance);

        protected void Validate(double weight, double distance)
        {
            if (weight <= 0)
                throw new ArgumentException("Вес должен быть больше нуля.");
            if (distance <= 0)
                throw new ArgumentException("Расстояние должно быть больше нуля.");
        }
    }
}