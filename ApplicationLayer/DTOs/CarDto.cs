using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DTOs
{
    public enum CarStatus
    {
        FREE,
        BUSY
    }
    public class CarDto
    {
        public long CarId { get; set; }
        public string RegistrationNumber { get; set; }
        public double XPosition { get; set; }
        public double YPosition { get; set; }
        public double CurrentDistance { get; set; }
        public double TotalDistance { get; set; }
        public CarStatus Status { get; set; }
    }
}
