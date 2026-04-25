using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Policies;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Factories
{
    public class FreeMinutesPolicyFactory
    {
        public IFreeMinutesPolicy Create(Driver driver)
        {
            IFreeMinutesPolicy policy = new StandardFreeMinutePolicy();
            if (driver.IsVIP)
                policy = new VIPFreeMinutePolicy();

            return policy;
        }
    }
}
