using DDD.CarRental.Core.ApplicationLayer.DTOs;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace DDD.CarRental.Core.ApplicationLayer.Mappers
{
    public class Mapper
    {
        public CarDto Map(Car car)
        {
            return new CarDto()
            {
                CarId = car.Id,
                RegistrationNumber = car.RegistrationNumber,
                XPosition = car.Position.XPosition,
                YPosition = car.Position.YPosition,
                CurrentDistance = car.CurrentDistance.Value,
                TotalDistance = car.TotalDistance.Value,
                Status = (DTOs.CarStatus)car.Status,
            };
        }

        public DriverDto Map(Driver d)
        {
            return new DriverDto()
            {
                DriverId = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                LicenceNumber = d.LicenceNumber,
                IsVIP = d.IsVIP,
                Status = (DTOs.DriverStatusDto)d.Status,
                FreeMinutesBalance = d.FreeMinutesBalance
            };
        }

        public RentalDto Map(Rental r)
        {
            return new RentalDto()
            {
                RentalId = r.Id,
                Started = r.Started,
                Finished = r.Finished,
                Total = r.Total.Amount,
                DriverId = r.Driver.DriverId,            
                RegistrationNumber = r.Car.RegistrationNumber, 
                CarId = r.Car.CarId,                    
                FreeMinutesGranted = r.FreeMinutesGranted
            };
        }
    }
}
