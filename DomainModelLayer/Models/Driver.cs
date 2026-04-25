using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public enum DriverStatus
    {
        Active = 0,  
        Blocked = 1  
    }
    public class Driver : Entity, IAggregateRoot
    {
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }
        public string LicenceNumber { get; protected set; }
        public DriverStatus Status { get; protected set; }
        public bool IsVIP { get; protected set; }

        public int FreeMinutesBalance { get; protected set; }
        protected Driver() { }

        public Driver(long driverId, string firstName, string lastName, string licenceNumber, bool isVIP = false)
            : base(driverId)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentNullException(nameof(firstName), "First name cannot be empty.");
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentNullException(nameof(lastName), "Last name cannot be empty.");
            if (string.IsNullOrWhiteSpace(licenceNumber))
                throw new ArgumentNullException(nameof(licenceNumber), "Licence number cannot be empty.");

            FirstName = firstName;
            LastName = lastName;
            LicenceNumber = licenceNumber;
            Status = DriverStatus.Active;
            IsVIP = isVIP;
            FreeMinutesBalance = 0;

            AddDomainEvent(new DriverCreatedDomainEvent(this.Id, this.FirstName, this.LastName, this.LicenceNumber, this.IsVIP));
        }

        public void AddFreeMinutes(int minutes)
        {
            if (minutes < 0)
                throw new ArgumentException(
                    "Minutes cannot be negative.");

            FreeMinutesBalance += minutes;
        }
    }

}
