using DDD.CarRental.Core.DomainModelLayer.Factories;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.CarRental.Core.ApplicationLayer.Commands.Handlers
{
    public class CommandHandler
    {
        private ICarRentalUnitOfWork _unitOfWork;
        private readonly FreeMinutesPolicyFactory _freeMinutesPolicyFactory;
        private readonly IPositionService _positionService;
        private readonly RentalFactory _rentalFactory; 

        public CommandHandler(ICarRentalUnitOfWork unitOfWork, FreeMinutesPolicyFactory freeMinutesPolicyFactory, IPositionService positionService, RentalFactory rentalFactory)
        {
            _unitOfWork = unitOfWork;
            _freeMinutesPolicyFactory = freeMinutesPolicyFactory;
            _positionService = positionService;
            _rentalFactory = rentalFactory;
        }

        public void Execute(CreateDriverCommand command)
        {
            Driver driver = _unitOfWork.DriverRepository.Get(command.DriverId);
            if (driver != null)
                throw new InvalidOperationException($"Driver '{command.DriverId}' already exists.");

            driver = new Driver(command.DriverId, command.FirstName, command.LastName, command.LicenceNumber, command.IsVIP);

            this._unitOfWork.DriverRepository.Insert(driver);
            this._unitOfWork.Commit();
        }

        public void Execute(CreateCarCommand command)
        {
            Car car = _unitOfWork.CarRepository.Get(command.CarId);
            if (car != null)
                throw new InvalidOperationException($"Car '{command.CarId}' already exists.");

            car = new Car(command.CarId, command.RegistrationNumber, new Position(command.XPosition, command.YPosition), new Money(command.PricePerMin));

            _unitOfWork.CarRepository.Insert(car);
            _unitOfWork.Commit();
        }

        public void Execute(RentCarCommand command)
        {
            Car car = _unitOfWork.CarRepository.Get(command.CarId)
                ?? throw new KeyNotFoundException($"Car '{command.CarId}' not found.");

            Driver driver = _unitOfWork.DriverRepository.Get(command.DriverId)
                ?? throw new KeyNotFoundException($"Driver '{command.DriverId}' not found.");

            Rental rental = _rentalFactory.Create(command.RentalId, DateTime.UtcNow, car, driver);

            IFreeMinutesPolicy policy = _freeMinutesPolicyFactory.Create(driver);
            rental.RegisterPolicy(policy);

           

            _unitOfWork.RentalRepository.Insert(rental);
            _unitOfWork.Commit();
        }

        public void Execute(ReturnCarCommand command)
        {
            Rental rental = _unitOfWork.RentalRepository.Get(command.RentalId)
                ?? throw new KeyNotFoundException($"Rental '{command.RentalId}' not found.");

            Car car = _unitOfWork.CarRepository.Get(rental.Car.CarId)
                ?? throw new KeyNotFoundException($"Car '{rental.Car.CarId}' not found.");

            Driver driver = _unitOfWork.DriverRepository.Get(rental.Driver.DriverId)
                ?? throw new KeyNotFoundException($"Driver '{rental.Driver.DriverId}' not found.");

            var position = _positionService.GetCurrentPosition(car.Id);
            car.UpdatePosition(position);

            IFreeMinutesPolicy policy = _freeMinutesPolicyFactory.Create(driver);
            rental.RegisterPolicy(policy);

            rental.End(DateTime.UtcNow);

            driver.AddFreeMinutes(rental.FreeMinutesGranted);



            _unitOfWork.Commit();
        }
    }
}
