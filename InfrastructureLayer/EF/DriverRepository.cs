using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System.Linq;

namespace DDD.CarRental.Core.InfrastructureLayer.EF
{
    public class DriverRepository : Repository<Driver>, IDriverRepository
    {

        public DriverRepository(CarRentalDbContext context)
            : base(context)
        {
        }

        public Driver GetDriverByNumber(string licenceNumber)
        {
            return _context.Drivers
                .FirstOrDefault(d => d.LicenceNumber == licenceNumber);
        }

        public Driver GetDriverByName(string firstName, string lastName)
        {
            return _context.Drivers
                .FirstOrDefault(d =>
                    d.FirstName == firstName &&
                    d.LastName == lastName);
        }
    }
}
