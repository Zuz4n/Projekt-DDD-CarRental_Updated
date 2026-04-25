using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Services
{
    public class PositionService : IPositionService
    {
        private readonly Random _random = new Random();

        public Position GetCurrentPosition(long carId)
        {
            double XPosition = _random.NextDouble() * 180 - 90;
            double YPosition = _random.NextDouble() * 360 - 180;

            return new Position(XPosition, YPosition);
        }
    }
}
