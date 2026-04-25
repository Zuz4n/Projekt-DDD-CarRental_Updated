using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class RentedCar : ValueObject
    {
        public long CarId { get; private set; }
        public string RegistrationNumber { get; private set; }
        public Money PricePerMin { get; private set; }

        protected RentedCar() { }

        public RentedCar(long carId, string registrationNumber, Money pricePerMin)
        {
            CarId = carId;
            RegistrationNumber = registrationNumber;
            PricePerMin = pricePerMin;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return CarId;
            yield return PricePerMin;
        }
    }
}
