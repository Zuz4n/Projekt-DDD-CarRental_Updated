using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System.Collections.Generic;
using System.Linq;

namespace DDD.CarRental.Core.InfrastructureLayer.EF
{
    public class CarRentalUnitOfWork : ICarRentalUnitOfWork
    {
        private CarRentalDbContext _dbContext;
        private IDomainEventPublisher _eventPublisher;
        public ICarRepository CarRepository { get; protected set; }
        public IDriverRepository DriverRepository { get; protected set; }
        public IRentalRepository RentalRepository { get; protected set; }
        


        public CarRentalUnitOfWork(
            CarRentalDbContext context,
            IDomainEventPublisher eventPublisher,
            ICarRepository carRepository,
            IDriverRepository driverRepository,
            IRentalRepository rentalRepository)
        {
            _dbContext = context;
            _eventPublisher = eventPublisher;
            CarRepository = carRepository;
            DriverRepository = driverRepository;
            RentalRepository = rentalRepository;
        }

        public void Commit()
        {
            var entities = _dbContext.ChangeTracker.Entries<Entity>()
                .Select(x => x.Entity);

            var domainEvents = _dbContext.ChangeTracker.Entries<Entity>()
                .SelectMany(x => x.Entity.DomainEvents)
                .OrderBy(e => e.Created)
                .ToList();

            foreach (dynamic @event in domainEvents)
                _eventPublisher.Publish(@event);

            foreach (var entity in entities)
                entity.RemoveAllDomainEvents();

            _dbContext.SaveChanges();
        }

        public void Dispose()
        { }
        public void RejectChanges()
        { }
    }
}
