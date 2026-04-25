using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.ApplicationLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DomainEventHandlers
{
    public class MarkCarAsRentedWhenCarRentedDomainEventHandler : IEventHandler<CarRentedDomainEvent>
    {
        private readonly ICarRepository _carRepository;

        public MarkCarAsRentedWhenCarRentedDomainEventHandler(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public void Handle(CarRentedDomainEvent eventData)
        {
            var car = _carRepository.Get(eventData.Rental.Car.CarId);
            car.MarkAsRented();
        }
    }
}
