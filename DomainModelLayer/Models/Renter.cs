using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DDD.SharedKernel.DomainModelLayer.Implementations;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Renter : ValueObject
    {
        public long DriverId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string LicenceNumber { get; private set; }

        protected Renter() { }

        public Renter(long driverId, string firstName, string lastName, string licenceNumber)
        {
            DriverId = driverId;
            FirstName = firstName;
            LastName = lastName;
            LicenceNumber = licenceNumber;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return DriverId;
        }
    }
}
