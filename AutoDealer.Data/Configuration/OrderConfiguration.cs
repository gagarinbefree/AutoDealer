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
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.OrderNumber)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(e => e.OrderDate)
                .IsRequired();
            builder.Property(e => e.CustomerName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(e => e.Car)
                .WithMany(c => c.SalesOrders)
                .HasForeignKey(e => e.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.OrderNumber)
                .IsUnique();
            builder.HasIndex(e => e.CarId);
            builder.HasIndex(e => e.OrderDate);
        }
    }
}
