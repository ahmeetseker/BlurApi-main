using Microsoft.EntityFrameworkCore;
using BlurApi.Models;

namespace BlurApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            Console.WriteLine("Connected to database.");
        }

        public DbSet<Enterprise> Enterprises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enterprise>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.OwnsOne(e => e.TaxAddress);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}