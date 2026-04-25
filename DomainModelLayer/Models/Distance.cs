using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Distance : ValueObject
    {
        public double Value { get; private set; }
        public string Unit { get; private set; }

        public static Distance Zero => new Distance(0, "km");

        protected Distance() { }

        public Distance(double value, string unit)
        {
            if (value < 0) throw new ArgumentException("Distance cannot be negative.");
            Value = value;
            Unit = unit;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
            yield return Unit;
        }
    }

}
