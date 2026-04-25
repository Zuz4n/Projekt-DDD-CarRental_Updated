using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.CarRental.Core.InfrastructureLayer.EF;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DDD.CarRental.Core.InfrastructureLayer.EF
{
    public class CarRepository : Repository<Car>, ICarRepository
    {

        public CarRepository(CarRentalDbContext context)
            : base(context)
        {
        }

        public Car GetCarByNumber(string registrationNumber)
        {
            return _context.Cars
                .FirstOrDefault(c => c.RegistrationNumber == registrationNumber);
        }

        public Car GetCarById(long carId)
        {
            return _context.Cars
                .FirstOrDefault(c => c.Id == carId);
        }

        public IList<Car> GetAllCars()
        {
            return _context.Cars
                .AsNoTracking()
                .ToList();
        }
    }
}
