using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Factories
{
    public class RentalFactory
    {
        private IDomainEventPublisher _domainEventPublisher;

        public RentalFactory(IDomainEventPublisher domainEventPublisher)
        {
            this._domainEventPublisher = domainEventPublisher;
        }

        public Rental Create(long rentalId, DateTime started, Car car, Driver driver)
        {
            CheckIfDriverIsActive(driver);
            CheckIfCarIsFree(car);

            var rentedCar = new RentedCar(car.Id, car.RegistrationNumber, car.PricePerMin);
            var renter = new Renter(driver.Id, driver.FirstName, driver.LastName, driver.LicenceNumber);

            return new Rental(rentalId, rentedCar, renter, started);
        }

        private void CheckIfDriverIsActive(Driver driver)
        {
            if (driver.Status != DriverStatus.Active)
                throw new Exception($"Driver '{driver.Id}' is not active");
        }

        private void CheckIfCarIsFree(Car car)
        {
            if (car.Status != CarStatus.FREE)
                throw new Exception($"Car '{car.Id}' is not free");
        }
    }
}
