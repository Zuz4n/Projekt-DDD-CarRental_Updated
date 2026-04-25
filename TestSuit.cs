using DDD.CarRental.Core.ApplicationLayer.Commands;
using DDD.CarRental.Core.ApplicationLayer.Commands.Handlers;
using DDD.CarRental.Core.ApplicationLayer.Queries;
using DDD.CarRental.Core.ApplicationLayer.Queries.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.CarRental.ConsoleTest
{
    public class TestSuit
    {
        private IServiceProvider _serviceProvide;
        private CommandHandler _commandHandler;
        private QueryHandler _queryHandler;

        public TestSuit(IServiceCollection serviceCollection)
        {
            _serviceProvide = serviceCollection.BuildServiceProvider();

            _commandHandler = _serviceProvide.GetRequiredService<CommandHandler>();
            _queryHandler = _serviceProvide.GetRequiredService<QueryHandler>();
        }

        public void Run()
        {
            long carId = 101;
            long driverId = 201;
            long rentalId = 301;

            Console.WriteLine("TEST DDD CAR RENTAL");

            _commandHandler.Execute(new CreateCarCommand()
            {
                CarId = carId,
                RegistrationNumber = "WAW 12345",
                PricePerMin = 1.5m,
                XPosition = 52.2297,
                YPosition = 21.0122
            });
            Console.WriteLine("\n[KOMENDA] Utworzono samochód WAW 12345.");

            _commandHandler.Execute(new CreateDriverCommand()
            {
                DriverId = driverId,
                FirstName = "Jan",
                LastName = "Kowalski",
                LicenceNumber = "PRAWO-123",
                IsVIP = true 
            });
            Console.WriteLine("[KOMENDA] Utworzono kierowcę (VIP) Jana Kowalskiego.");

            var carBefore = _queryHandler.Execute(new GetCarQuery() { CarId = carId });
            Console.WriteLine($"[ZAPYTANIE] Status auta: {carBefore.Status} (Powinno być FREE)");

            Console.WriteLine("\n[KOMENDA] Jan Kowalski wynajmuje auto...");
            _commandHandler.Execute(new RentCarCommand()
            {
                RentalId = rentalId,
                CarId = carId,
                DriverId = driverId
            });

            var carRented = _queryHandler.Execute(new GetCarQuery() { CarId = carId });
            Console.WriteLine($"[ZAPYTANIE] Status auta po wynajmie: {carRented.Status} (Powinno być BUSY)");

            var rentals = _queryHandler.Execute(new GetAllRentalsQuery());
            foreach (var r in rentals)
            {
                Console.WriteLine($"[ZAPYTANIE] Znaleziono wynajem! Auto: {r.RegistrationNumber}, Kierowca: {r.Driver}");
            }

            Console.WriteLine("\n[KOMENDA] Jan Kowalski zwraca auto...");
            _commandHandler.Execute(new ReturnCarCommand()
            {
                RentalId = rentalId
            });

            var finishedRental = _queryHandler.Execute(new GetRentalQuery() { RentalId = rentalId });
            Console.WriteLine($"[ZAPYTANIE] Wynajem zakończony. Koszt: {finishedRental.Total} PLN, Wykorzystano darmowych minut: {finishedRental.FreeMinutesGranted}");

            var returnedCar = _queryHandler.Execute(new GetCarQuery() { CarId = carId });
            Console.WriteLine($"[ZAPYTANIE] Status auta po zwrocie: {returnedCar.Status} (Powinno wrócić do FREE)");

            Console.WriteLine("\n=== TEST ZAKOŃCZONY SUKCESEM ===");
            Console.ReadLine(); 
    }
}
