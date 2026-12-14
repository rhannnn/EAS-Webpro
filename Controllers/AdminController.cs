using FinalExam.Data;
using FinalExam.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/admin/dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        ViewBag.TotalCars = await _db.Cars.CountAsync();
        ViewBag.AvailableCars = await _db.Cars.CountAsync(car => car.Status == "available");
        ViewBag.TotalCustomers = await _db.Users.CountAsync(user => user.Role == "customer");
        ViewBag.PendingBookings = await _db.Bookings.CountAsync(booking => booking.Status == BookingStatuses.Pending);
        ViewBag.Revenue = await _db.Bookings
            .Where(booking => booking.Status == BookingStatuses.Approved || booking.Status == BookingStatuses.Completed)
            .SumAsync(booking => booking.TotalPrice);

        ViewBag.LatestBookings = await _db.Bookings
            .Include(booking => booking.User)
            .Include(booking => booking.Car)
            .OrderByDescending(booking => booking.Id)
            .Take(5)
            .ToListAsync();

        return View();
    }
}
