using Dapper;
using DDD.CarRental.Core.ApplicationLayer.DTOs;
using DDD.CarRental.Core.ApplicationLayer.Mappers;
using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.CarRental.Core.InfrastructureLayer.EF;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DDD.CarRental.Core.ApplicationLayer.Queries.Handlers
{
    public class QueryHandler
    {
        private CarRentalDbContext _dbContext;
        private Mapper _mapper;

        public QueryHandler(CarRentalDbContext context, Mapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        public List<CarDto> Execute(GetAllCarsQuery query)
        {
            var cars = _dbContext.Cars
                .AsNoTracking()
                .ToList();

            return cars.Select(c => _mapper.Map(c)).ToList();
        }

        public CarDto Execute(GetCarQuery query)
        {
            Car car = _dbContext.Cars
                .AsNoTracking()
                .FirstOrDefault(c => c.Id == query.CarId);

            if (car == null)
                throw new Exception($"Could not find car '{query.CarId}'");

            return _mapper.Map(car);
        }

        public List<DriverDto> Execute(GetAllDriversQuery query)
        {
            var drivers = _dbContext.Drivers
                .AsNoTracking()
                .ToList();

            return drivers.Select(d => _mapper.Map(d)).ToList();
        }

        public DriverDto Execute(GetDriverQuery query)
        {
            Driver driver = _dbContext.Drivers
                .AsNoTracking()
                .FirstOrDefault(d => d.Id == query.DriverId);

            if (driver == null)
                throw new Exception($"Could not find driver '{query.DriverId}'");

            return _mapper.Map(driver);
        }

        public List<RentalDto> Execute(GetAllRentalsQuery query)
        {
            string sql =
                @"SELECT 
                    Id AS RentalId,
                    Started,
                    Finished,
                    TotalAmount_Amount AS Total,
                    Driver_DriverId AS DriverId,
                    Driver_FirstName || ' ' || Driver_LastName AS Driver,
                    Car_CarId AS CarId,
                    Car_RegistrationNumber AS RegistrationNumber,
                    FreeMinutesGranted
                FROM Rentals";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;

            using var connection = new SqliteConnection(connectionString);

            return connection.Query<RentalDto>(sql).ToList();
        }

        public RentalDto Execute(GetRentalQuery query)
        {
            string sql =
                @"SELECT 
                    Id AS RentalId,
                    Started,
                    Finished,
                    TotalAmount_Amount AS Total,
                    Driver_DriverId AS DriverId,
                    Driver_FirstName || ' ' || Driver_LastName AS Driver,
                    Car_CarId AS CarId,
                    Car_RegistrationNumber AS RegistrationNumber,
                    FreeMinutesGranted
                FROM Rentals
                WHERE Id = @rentalId";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;

            using var connection = new SqliteConnection(connectionString);

            return connection.QueryFirstOrDefault<RentalDto>(sql, new { rentalId = query.RentalId });
        }
    }
}
