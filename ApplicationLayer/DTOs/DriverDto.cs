using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DTOs
{
    public enum DriverStatusDto
    {
        Active = 0, 
        Blocked = 1  
    }
    public class DriverDto
    {
        public long DriverId { get; set; }
        public string LicenceNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsVIP { get; set; }
        public int FreeMinutesBalance { get; set; }
        public DriverStatusDto Status { get; set; }
    }
}
