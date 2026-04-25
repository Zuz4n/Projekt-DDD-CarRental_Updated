using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.SharedKernel.InfrastructureLayer;
using System.Numerics;

namespace DDD.CarRental.Core.DomainModelLayer.Interfaces
{
    public interface IDriverRepository : IRepository<Driver>
    {
        Driver GetDriverByNumber(string licenceNumber);
        Driver GetDriverByName(string firstName, string lastName);
    }

}
