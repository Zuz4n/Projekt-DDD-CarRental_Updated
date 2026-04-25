using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;


namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public enum CarStatus
    {
        FREE = 0,
        BUSY = 1
    }

    public class Car : Entity, IAggregateRoot
    {
        public string RegistrationNumber { get; protected set; }
        public Position Position { get; protected set; }
        public Distance CurrentDistance { get; protected set; }
        public Distance TotalDistance { get; protected set; }
        public Money PricePerMin { get; protected set; }
        public CarStatus Status { get; protected set; }


        protected Car() { }

        public Car(long carId, string registrationNumber, Position position, Money pricePerMin)
            : base(carId)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                throw new ArgumentNullException("Registration number is empty.");

            this.RegistrationNumber = registrationNumber;
            this.Position = position ?? throw new ArgumentNullException(nameof(position));
            this.PricePerMin = pricePerMin ?? throw new ArgumentNullException(nameof(pricePerMin));
            this.CurrentDistance = Distance.Zero;
            this.TotalDistance = Distance.Zero;
            this.Status = CarStatus.FREE;
        }

        public void UpdatePosition(Position newPosition)
        {
            this.Position = newPosition ?? throw new ArgumentNullException(nameof(newPosition));
        }

        public void MarkAsRented()
        {
            if (Status != CarStatus.FREE)
                throw new InvalidOperationException($"Car '{RegistrationNumber}' is not available.");

            Status = CarStatus.BUSY;
            CurrentDistance = Distance.Zero;
        }

        public void MarkAsAvailable()
        {
            if (Status != CarStatus.BUSY)
                throw new InvalidOperationException($"Car '{RegistrationNumber}' is not rented.");

            Status = CarStatus.FREE;
        }
    }
}
