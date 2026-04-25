using DDD.CarRental.Core.InfrastructureLayer.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.CarRental.ConsoleTest
{
    public class TestUtils
    {
        public static CarRentalDbContext InitializeCarRentalContext()
        {
          
            var sqliteConnectionString = @"Data Source=CarRental_DDD.db";
            var options = new DbContextOptionsBuilder<CarRentalDbContext>()
                .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddDebug()))  
                .UseSqlite(sqliteConnectionString)
                .Options;

            // Scaffold-DbContext "Server=(localdb)\mssqllocaldb;Database=_assecurity_S3;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir ScadaInfrastructure\Models


            //// baza danych MS SQL
            //// wymagana instalacja pakietu Microsoft.EntityFrameworkCore.SqlServer
            //var connectionString = @"Server=(localdb)\mssqllocaldb;Database=CarRental_DDD;Trusted_Connection=True;";
            //var options = new DbContextOptionsBuilder<CarRentalDbContext>()
            //    .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddDebug()))   // umożliwia m.in. podglądanie SQL generowanego przez EF
            //    .UseSqlServer(connectionString)
            //    .Options;

            var context = new CarRentalDbContext(options);

            return context;
        }
    }
}
