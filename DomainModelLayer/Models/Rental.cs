using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Text;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Rental : Entity, IAggregateRoot
    {
        public DateTime Started { get; protected set; }
        public DateTime? Finished { get; protected set; }
        public Money Total { get; protected set; }

        public int FreeMinutesGranted { get; protected set; }

        public Renter Driver { get; protected set; }
        public RentedCar Car { get; protected set; }

        private IFreeMinutesPolicy _policy;

        protected Rental() { }

        public Rental(long rentalId, RentedCar car, Renter driver, DateTime started)
            : base(rentalId)
        {
            this.Car = car ?? throw new ArgumentNullException(nameof(car));
            this.Driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.Started = started;
            this.Total = new Money(0);

            this.AddDomainEvent(new CarRentedDomainEvent(this));
        }

        public void RegisterPolicy(IFreeMinutesPolicy policy)
        {
            this._policy = policy ?? throw new ArgumentNullException("Empty free minutes policy");
        }

        public void End(DateTime finished)
        {
            if (this.Finished.HasValue)
                throw new InvalidOperationException("Rental has already been finished.");

            if (finished < Started)
                throw new ArgumentException("Exit date and time is earlier than enter date and time.");

            this.Finished = finished;

            int totalMinutes = (int)(this.Finished.Value - Started).TotalMinutes;

            if (this._policy != null)
            {
                this.FreeMinutesGranted = this._policy.GetFreeMinutes();
            }

            int payableMinutes = Math.Max(0, totalMinutes - FreeMinutesGranted);

            this.Total = this.Car.PricePerMin.MultiplyBy(payableMinutes);

            this.AddDomainEvent(new CarReturnedDomainEvent(this));
        }
    }

}
