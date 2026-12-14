using FinalExam.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        ViewBag.FeaturedCars = await _db.Cars
            .Where(car => car.Status == "available")
            .OrderByDescending(car => car.CreatedAt)
            .Take(3)
            .ToListAsync();

        ViewBag.Testimonials = await _db.Testimonials
            .OrderByDescending(item => item.CreatedAt)
            .Take(3)
            .ToListAsync();

        ViewBag.AvailableCount = await _db.Cars.CountAsync(car => car.Status == "available");

        return View();
    }

    [HttpGet("/error")]
    public IActionResult Error() => View();
}
