using FinalExam.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).HasMaxLength(255).IsRequired();
            entity.Property(user => user.Name).HasMaxLength(255).IsRequired();
            entity.Property(user => user.Role).HasMaxLength(20).HasDefaultValue("customer");
            entity.ToTable(table =>
                table.HasCheckConstraint("CK_Users_Role", "Role IN ('admin','customer')"));
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.Property(car => car.Name).HasMaxLength(255).IsRequired();
            entity.Property(car => car.Brand).HasMaxLength(255).IsRequired();
            entity.Property(car => car.Category).HasMaxLength(50).IsRequired();
            entity.Property(car => car.Status).HasMaxLength(20).HasDefaultValue("available");
            entity.Property(car => car.PricePerDay).HasPrecision(12, 2);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Cars_Category", "Category IN ('Supercar','Luxury Sedan','Motorsport','SUV')");
                table.HasCheckConstraint("CK_Cars_Status", "Status IN ('available','rented')");
            });
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(booking => booking.TotalPrice).HasPrecision(14, 2);
            entity.Property(booking => booking.Status).HasMaxLength(20).HasDefaultValue("pending");
            entity.HasIndex(booking => new { booking.CarId, booking.StartDate, booking.EndDate });
            entity.HasOne(booking => booking.User)
                .WithMany(user => user.Bookings)
                .HasForeignKey(booking => booking.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(booking => booking.Car)
                .WithMany(car => car.Bookings)
                .HasForeignKey(booking => booking.CarId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.ToTable(table =>
                table.HasCheckConstraint("CK_Bookings_Status", "Status IN ('pending','approved','completed','cancelled')"));
        });

        modelBuilder.Entity<Testimonial>(entity =>
        {
            entity.Property(item => item.UserName).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Comment).IsRequired();
            entity.ToTable(table =>
                table.HasCheckConstraint("CK_Testimonials_Rating", "Rating >= 1 AND Rating <= 5"));
        });
    }
}
