using FinalExam.Data;
using FinalExam.Helpers;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

public class TestimonialsController : Controller
{
    private const int PageSize = 9;
    private readonly AppDbContext _db;

    public TestimonialsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/testimonials")]
    public async Task<IActionResult> Index(int page = 1)
    {
        await LoadIndex(page);
        return View();
    }

    [Authorize]
    [HttpPost("/testimonials")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Store(string? comment, int rating)
    {
        if (string.IsNullOrWhiteSpace(comment) || comment.Length > 500)
        {
            TempData["error"] = "Komentar wajib diisi dan maksimal 500 karakter.";
        }
        else if (rating < 1 || rating > 5)
        {
            TempData["error"] = "Rating harus antara 1 sampai 5.";
        }
        else
        {
            _db.Testimonials.Add(new Testimonial
            {
                UserName = User.GetUserName(),
                Comment = comment.Trim(),
                Rating = rating
            });

            await _db.SaveChangesAsync();
            TempData["success"] = "Terima kasih atas testimoni Anda.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadIndex(int page)
    {
        var query = _db.Testimonials.OrderByDescending(item => item.Id);
        var total = await query.CountAsync();
        var items = await query.Skip((Math.Max(page, 1) - 1) * PageSize).Take(PageSize).ToListAsync();
        var paged = new PagedResult<Testimonial>(items, total, page, PageSize);

        ViewBag.Testimonials = paged;
        ViewBag.Pager = PagerViewModel.Create(paged, "/testimonials");
    }
}
