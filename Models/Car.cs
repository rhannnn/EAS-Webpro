using System.ComponentModel.DataAnnotations.Schema;

namespace FinalExam.Models;

public class Car
{
    public static readonly string[] Categories = ["Supercar", "Luxury Sedan", "Motorsport", "SUV"];

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public int Hp { get; set; }
    public int TopSpeed { get; set; }
    public string Status { get; set; } = "available";
    public string? Image { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [NotMapped]
    public string ImageUrl => string.IsNullOrEmpty(Image)
        ? "/images/placeholder-car.svg"
        : "/uploads/cars/" + Image;
}
