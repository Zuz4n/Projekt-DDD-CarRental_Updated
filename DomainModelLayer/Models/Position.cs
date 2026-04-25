using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Position : ValueObject
    {
        public double XPosition { get; private set; }
        public double YPosition { get; private set; }
        public string Unit { get; private set; } 

        protected Position() { }

        public Position(double xposition, double yposition, string unit = "km")
        {
            XPosition = xposition;
            YPosition = yposition;
            Unit = unit;
        }

        public Distance CalculateDistance(Position other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            var dx = this.XPosition - other.XPosition;
            var dy = this.YPosition - other.YPosition;
            var result = Math.Sqrt(dx * dx + dy * dy);

            return new Distance(result, this.Unit);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return XPosition;
            yield return YPosition;
            yield return Unit;
        }
    }

}
