using Microsoft.EntityFrameworkCore;
using System;

namespace Pozdravlyator
{
    public class AppDbContext : DbContext
    {
        public DbSet<Birthday> Birthdays { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=birthdays.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Birthday>()
                .HasKey(b => b.Id);

            modelBuilder.Entity<Birthday>()
                .Property(b => b.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Birthday>()
                .Property(b => b.LastName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Birthday>()
                .Property(b => b.PhoneNumber)
                .HasMaxLength(20);

            modelBuilder.Entity<Birthday>()
                .Property(b => b.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<Birthday>()
                .Property(b => b.Notes)
                .HasMaxLength(500);
        }
    }
}