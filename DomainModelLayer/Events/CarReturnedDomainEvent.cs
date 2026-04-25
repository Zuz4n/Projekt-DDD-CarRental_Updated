using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Events
{
    public class CarReturnedDomainEvent : DomainEvent
    {
        public Rental Rental { get; private set; }

        public CarReturnedDomainEvent(Rental rental)
        {
            this.Rental = rental;
        }
    }
}
