using FinalExam.Data;
using FinalExam.Helpers;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

[Authorize(Roles = "admin")]
public class AdminBookingsController : Controller
{
    private const int PageSize = 10;
    private readonly AppDbContext _db;

    public AdminBookingsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/admin/bookings")]
    public async Task<IActionResult> Index(string? status, int page = 1)
    {
        var query = _db.Bookings
            .Include(booking => booking.User)
            .Include(booking => booking.Car)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(booking => booking.Status == status);
        }

        query = query.OrderByDescending(booking => booking.Id);

        var total = await query.CountAsync();
        var items = await query.Skip((Math.Max(page, 1) - 1) * PageSize).Take(PageSize).ToListAsync();
        var paged = new PagedResult<Booking>(items, total, page, PageSize);

        ViewBag.Bookings = paged;
        ViewBag.Status = status;
        ViewBag.Statuses = BookingStatuses.All;
        ViewBag.Pager = PagerViewModel.Create(paged, "/admin/bookings",
            new Dictionary<string, string?> { ["status"] = status });

        return View();
    }

    [HttpPost("/admin/bookings/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string? status)
    {
        if (status is null || !BookingStatuses.All.Contains(status))
        {
            TempData["error"] = "Status booking tidak valid.";
            return RedirectToAction(nameof(Index));
        }

        var booking = await _db.Bookings.Include(item => item.Car).FirstOrDefaultAsync(item => item.Id == id);
        if (booking is null)
        {
            return NotFound();
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();

        booking.Status = status;
        booking.UpdatedAt = DateTime.UtcNow;

        if (status == BookingStatuses.Approved)
        {
            booking.Car.Status = "rented";
            booking.Car.UpdatedAt = DateTime.UtcNow;
        }

        if (status is BookingStatuses.Completed or BookingStatuses.Cancelled)
        {
            booking.Car.Status = "available";
            booking.Car.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["success"] = "Status booking berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }
}
