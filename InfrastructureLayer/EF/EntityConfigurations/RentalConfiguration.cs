using DDD.CarRental.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedNever();
            builder.Ignore(r => r.DomainEvents);

            builder.OwnsOne(r => r.Total, m =>
            {
                m.Property(x => x.Amount).HasColumnName("TotalAmount_Amount");
                m.Property(x => x.Currency).HasColumnName("TotalAmount_Currency");
            });

       
            builder.OwnsOne(r => r.Driver, db =>
            {
                db.Property(d => d.DriverId).HasColumnName("Driver_DriverId");
                db.Property(d => d.FirstName).HasColumnName("Driver_FirstName");
                db.Property(d => d.LastName).HasColumnName("Driver_LastName");
                db.Property(d => d.LicenceNumber).HasColumnName("Driver_LicenceNumber");
            });

            builder.OwnsOne(r => r.Car, cb =>
            {
                cb.Property(c => c.CarId).HasColumnName("Car_CarId");
                cb.Property(c => c.RegistrationNumber).HasColumnName("Car_RegistrationNumber");

                cb.OwnsOne(c => c.PricePerMin, pm =>
                {
                    pm.Property(m => m.Amount).HasColumnName("Car_PricePerMin_Amount");
                    pm.Property(m => m.Currency).HasColumnName("Car_PricePerMin_Currency");
                });
            });

            builder.Property(r => r.Started).IsRequired();
            builder.Property(r => r.Finished);
        }
    }
}
