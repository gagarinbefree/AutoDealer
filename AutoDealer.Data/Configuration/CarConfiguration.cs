using AutoDealer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Data.Configuration
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.Model)
                .WithMany(m => m.Cars)
                .HasForeignKey(e => e.ModelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Color)
                .WithMany(c => c.Cars)
                .HasForeignKey(e => e.ColorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Trim)
                .WithMany(t => t.Cars)
                .HasForeignKey(e => e.TrimId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(e => e.ModelId);
        }
    }
}
