using DDD.SharedKernel.DomainModelLayer.Implementations;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Events
{
    public class CarRentedDomainEvent : DomainEvent
    {
        public Rental Rental { get; private set; }

        public CarRentedDomainEvent(Rental rental)
        {
            this.Rental = rental;
        }
    }
}
