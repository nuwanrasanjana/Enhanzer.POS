using Enhanzer.POS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enhanzer.POS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<LocationDetail> LocationDetails { get; set; }
        public DbSet<Item> Items { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<LocationDetail>(entity =>
            {
                entity.ToTable("Location_Details");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.LocationCode)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(x => x.LocationName)
                    .IsRequired()
                    .HasMaxLength(100);
            });
            modelBuilder.Entity<Item>(entity =>
            {
                entity.ToTable("Items");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ItemName)
                    .IsRequired()
                    .HasMaxLength(100);
            });
        }
    }
}
