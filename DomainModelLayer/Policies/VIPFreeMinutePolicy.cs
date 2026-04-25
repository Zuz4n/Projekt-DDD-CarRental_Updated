using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Policies
{
    public class VIPFreeMinutePolicy : IFreeMinutesPolicy
    {
        public string Name { get; protected set; }

        public VIPFreeMinutePolicy()
        {
            this.Name = "VIP free minute policy";
        }

        public int GetFreeMinutes()
        {
            return 60;
        }
    }
}
