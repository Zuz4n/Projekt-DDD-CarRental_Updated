using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Policies
{
    public class StandardFreeMinutePolicy : IFreeMinutesPolicy
    {
        public string Name { get; protected set; }

        public StandardFreeMinutePolicy()
        {
            this.Name = "Standard free minute policy";
        }

        public int GetFreeMinutes()
        {
            return 0;
        }
    }
}
