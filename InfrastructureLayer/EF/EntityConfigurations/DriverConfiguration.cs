using DDD.CarRental.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.CarRental.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> driverConfiguration)
        {
            driverConfiguration.HasKey(c => c.Id);

            driverConfiguration.Property(v => v.Id).ValueGeneratedNever();

            driverConfiguration.Ignore(c => c.DomainEvents);

            driverConfiguration.HasIndex(d => d.LicenceNumber).IsUnique();
            driverConfiguration.Property(d => d.Status).HasConversion<int>();
            driverConfiguration.Property(d => d.IsVIP).IsRequired();
            driverConfiguration.Property(d => d.FreeMinutesBalance).IsRequired();
        }
    }

    
}
