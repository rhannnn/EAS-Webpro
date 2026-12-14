using FinalExam.Data;
using FinalExam.Helpers;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

public class FleetController : Controller
{
    private const int PageSize = 9;
    private readonly AppDbContext _db;

    public FleetController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/fleet")]
    public async Task<IActionResult> Index(string? search, string? category, string? sort, int page = 1)
    {
        var query = _db.Cars.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(car => car.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(car => car.Name.Contains(keyword) || car.Brand.Contains(keyword));
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(car => car.PricePerDay),
            "price_desc" => query.OrderByDescending(car => car.PricePerDay),
            _ => query.OrderByDescending(car => car.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((Math.Max(page, 1) - 1) * PageSize).Take(PageSize).ToListAsync();
        var paged = new PagedResult<Car>(items, total, page, PageSize);

        ViewBag.Cars = paged;
        ViewBag.Categories = Car.Categories;
        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.Pager = PagerViewModel.Create(paged, "/fleet", new Dictionary<string, string?>
        {
            ["search"] = search,
            ["category"] = category,
            ["sort"] = sort
        });

        return View();
    }

    [HttpGet("/fleet/{id:int}")]
    public async Task<IActionResult> Show(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        return View(car);
    }

    [Authorize]
    [HttpPost("/fleet/{id:int}/book")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int id, DateOnly startDate, DateOnly endDate)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (startDate < today)
        {
            TempData["error"] = "Tanggal mulai tidak boleh sebelum hari ini.";
            return RedirectToAction(nameof(Show), new { id });
        }

        if (endDate < startDate)
        {
            TempData["error"] = "Tanggal selesai tidak boleh sebelum tanggal mulai.";
            return RedirectToAction(nameof(Show), new { id });
        }

        if (car.Status != "available")
        {
            TempData["error"] = "Kendaraan sedang tidak tersedia.";
            return RedirectToAction(nameof(Show), new { id });
        }

        var overlap = await _db.Bookings.AnyAsync(booking =>
            booking.CarId == id &&
            (booking.Status == BookingStatuses.Pending || booking.Status == BookingStatuses.Approved) &&
            booking.StartDate <= endDate &&
            booking.EndDate >= startDate);

        if (overlap)
        {
            TempData["error"] = "Kendaraan sudah dipesan pada rentang tanggal tersebut.";
            return RedirectToAction(nameof(Show), new { id });
        }

        var days = endDate.DayNumber - startDate.DayNumber + 1;

        _db.Bookings.Add(new Booking
        {
            UserId = User.GetUserId(),
            CarId = car.Id,
            StartDate = startDate,
            EndDate = endDate,
            TotalPrice = days * car.PricePerDay,
            Status = BookingStatuses.Pending
        });

        await _db.SaveChangesAsync();

        TempData["success"] = "Booking berhasil dibuat, menunggu persetujuan admin.";
        return RedirectToAction("Index", "Bookings");
    }
}
