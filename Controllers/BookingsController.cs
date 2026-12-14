using FinalExam.Data;
using FinalExam.Helpers;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private const int PageSize = 10;
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/my-bookings")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var userId = User.GetUserId();
        var query = _db.Bookings
            .Where(booking => booking.UserId == userId)
            .Include(booking => booking.Car)
            .OrderByDescending(booking => booking.Id);

        var total = await query.CountAsync();
        var items = await query.Skip((Math.Max(page, 1) - 1) * PageSize).Take(PageSize).ToListAsync();
        var paged = new PagedResult<Booking>(items, total, page, PageSize);

        ViewBag.Bookings = paged;
        ViewBag.Pager = PagerViewModel.Create(paged, "/my-bookings");

        return View();
    }

    [HttpPost("/my-bookings/{id:int}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking is null)
        {
            return NotFound();
        }

        if (booking.UserId != User.GetUserId())
        {
            return Forbid();
        }

        if (booking.Status != BookingStatuses.Pending)
        {
            return Forbid();
        }

        booking.Status = BookingStatuses.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["success"] = "Booking dibatalkan.";
        return RedirectToAction(nameof(Index));
    }
}
