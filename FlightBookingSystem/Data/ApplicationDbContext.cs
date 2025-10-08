using FlightBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Конфигуриране на колоната Price за задаване на прецизност и мащаб
        modelBuilder.Entity<Flight>()
            .Property(f => f.Price)
            .HasColumnType("decimal(18,2)"); // задаваме прецизност 18 и мащаб 2
    }
}
