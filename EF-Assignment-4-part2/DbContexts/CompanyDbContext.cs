using EF_Assignment_4_part2.DbContexts.Inheritance;
using Microsoft.EntityFrameworkCore;

namespace EF_4.DbContexts;

public class CompanyDbContext : DbContext
{
    public CompanyDbContext() : base()
    {
        
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlServer(connectionString: "Server=DESKTOP-B0U6UIT\\SQLEXPRESS; Database=inherit; Trusted_Connection=True; TrustServerCertificate=True")
            //.UseLazyLoadingProxies()
            .EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyDbContext).Assembly);


        modelBuilder.Entity<Vehicle>()
            .HasDiscriminator<string>("VehicleType")
            .HasValue<Car>("Car")
            .HasValue<Bus>("Bus");

        modelBuilder.Entity<Payment>().ToTable("Payments");
        modelBuilder.Entity<CreditCardPayment>().ToTable("CreditCardPayments");
        modelBuilder.Entity<CashPayment>().ToTable("CashPayments");


        modelBuilder.Entity<Book>().ToTable("Books");
        modelBuilder.Entity<Electronics>().ToTable("Electronics");


    }






}
