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
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Ignore(c => c.DomainEvents);

            builder.HasIndex(c => c.RegistrationNumber).IsUnique();

            builder.OwnsOne(c => c.Position, p =>
            {
                p.Property(x => x.XPosition).HasColumnName("XPosition");
                p.Property(x => x.YPosition).HasColumnName("YPosition");
            });

            builder.OwnsOne(c => c.CurrentDistance);
            builder.OwnsOne(c => c.TotalDistance);

            builder.OwnsOne(c => c.PricePerMin);

            builder.Property(c => c.Status)
                .HasConversion<int>();

        }
    }
}
