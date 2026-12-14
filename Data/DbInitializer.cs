using FinalExam.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any())
        {
            return;
        }

        IPasswordHasher<AppUser> hasher = new PasswordHasher<AppUser>();

        var admin = new AppUser
        {
            Name = "Administrator",
            Email = "admin@prestige.test",
            PasswordHash = hasher.HashPassword(null!, "admin12345"),
            Role = "admin"
        };

        var customer = new AppUser
        {
            Name = "Customer Demo",
            Email = "customer@prestige.test",
            PasswordHash = hasher.HashPassword(null!, "customer12345"),
            Role = "customer"
        };

        db.Users.AddRange(admin, customer);

        var cars = new[]
        {
            new Car { Name = "Revuelto V12 Hybrid", Brand = "Lamborghini", Category = "Supercar", PricePerDay = 45000000m, Hp = 1015, TopSpeed = 350, Status = "available", Image = "1rxdnrjCa0w8PgJmDGTlHlrpQJUNVZ5PpGZ3MxLk.webp" },
            new Car { Name = "750S Spider", Brand = "McLaren", Category = "Supercar", PricePerDay = 36000000m, Hp = 740, TopSpeed = 332, Status = "available", Image = "4r9fd7IEerBknJyKFOXFedNOfcqKSXBTkdHyk0vQ.jpg" },
            new Car { Name = "Ghost Black Badge", Brand = "Rolls-Royce", Category = "Luxury Sedan", PricePerDay = 38000000m, Hp = 592, TopSpeed = 250, Status = "available", Image = "bkzCT8DcGJnXWDOZ6mV5QYXIZxm8w4IACGyYh6Pf.webp" },
            new Car { Name = "DBS", Brand = "Aston Martin", Category = "Luxury Sedan", PricePerDay = 32000000m, Hp = 715, TopSpeed = 340, Status = "available", Image = "JTqNdOwPAfavbGnwZG99AX9nhu8wFx14AScorkw9.webp" },
            new Car { Name = "296 GTB", Brand = "Ferrari", Category = "Motorsport", PricePerDay = 42000000m, Hp = 830, TopSpeed = 330, Status = "available", Image = "rSXsQkywHItZbxYdlgI24yTa2RCajahPswNwxOdx.jpg" },
            new Car { Name = "Urus Performante", Brand = "Lamborghini", Category = "SUV", PricePerDay = 28000000m, Hp = 657, TopSpeed = 306, Status = "available", Image = "sTBUyTT8E8jlZmu35FPfFtBFQxtp8fPNwLzs1lZ7.jpg" }
        };

        db.Cars.AddRange(cars);

        db.Testimonials.Add(new Testimonial
        {
            UserName = "H. Hartono W.",
            Comment = "Pelayanan eksklusif, mobil prima dan pengantaran tepat waktu.",
            Rating = 5
        });

        db.SaveChanges();
    }
}
