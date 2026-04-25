using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Events
{
    public class DriverCreatedDomainEvent : DomainEvent
    {
        public long DriverId { get; private set; }
        public string LicenceNumber { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public bool IsVIP { get; private set; }

        public DriverCreatedDomainEvent(long id, string firstname, string lastname, string licence, bool isVIP)
        {
            this.DriverId = id;
            this.FirstName = firstname;
            this.LastName = lastname;
            this.LicenceNumber = licence;
            this.IsVIP = isVIP;
        }
    }
}
