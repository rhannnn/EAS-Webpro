using FinalExam.Data;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers;

[Authorize(Roles = "admin")]
public class AdminCarsController : Controller
{
    private const int PageSize = 10;
    private const long MaxImageBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public AdminCarsController(AppDbContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    [HttpGet("/admin/cars")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var query = _db.Cars.OrderByDescending(car => car.Id);
        var total = await query.CountAsync();
        var items = await query.Skip((Math.Max(page, 1) - 1) * PageSize).Take(PageSize).ToListAsync();
        var paged = new PagedResult<Car>(items, total, page, PageSize);

        ViewBag.Cars = paged;
        ViewBag.Pager = PagerViewModel.Create(paged, "/admin/cars");

        return View();
    }

    [HttpGet("/admin/cars/create")]
    public IActionResult Create()
    {
        ViewBag.Categories = Car.Categories;
        return View(new CarFormViewModel());
    }

    [HttpPost("/admin/cars")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Store(CarFormViewModel model)
    {
        Validate(model, requireImage: true);
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Car.Categories;
            return View("Create", model);
        }

        var car = new Car
        {
            Name = model.Name.Trim(),
            Brand = model.Brand.Trim(),
            Category = model.Category,
            PricePerDay = model.PricePerDay,
            Hp = model.Hp,
            TopSpeed = model.TopSpeed,
            Status = model.Status,
            Image = await SaveImageAsync(model.Image!)
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        TempData["success"] = "Kendaraan berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/admin/cars/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        return car is null ? NotFound() : View(car);
    }

    [HttpGet("/admin/cars/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        ViewBag.Categories = Car.Categories;
        ViewBag.Car = car;

        return View(new CarFormViewModel
        {
            Name = car.Name,
            Brand = car.Brand,
            Category = car.Category,
            PricePerDay = car.PricePerDay,
            Hp = car.Hp,
            TopSpeed = car.TopSpeed,
            Status = car.Status
        });
    }

    [HttpPost("/admin/cars/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, CarFormViewModel model)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        Validate(model, requireImage: false);
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Car.Categories;
            ViewBag.Car = car;
            return View("Edit", model);
        }

        car.Name = model.Name.Trim();
        car.Brand = model.Brand.Trim();
        car.Category = model.Category;
        car.PricePerDay = model.PricePerDay;
        car.Hp = model.Hp;
        car.TopSpeed = model.TopSpeed;
        car.Status = model.Status;
        car.UpdatedAt = DateTime.UtcNow;

        if (model.Image is not null)
        {
            DeleteImage(car.Image);
            car.Image = await SaveImageAsync(model.Image);
        }

        await _db.SaveChangesAsync();

        TempData["success"] = "Data kendaraan berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/cars/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        _db.Cars.Remove(car);
        await _db.SaveChangesAsync();
        DeleteImage(car.Image);

        TempData["success"] = "Kendaraan dan file gambar berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void Validate(CarFormViewModel model, bool requireImage)
    {
        if (!Car.Categories.Contains(model.Category))
        {
            ModelState.AddModelError(nameof(CarFormViewModel.Category), "Kategori tidak valid.");
        }

        if (!new[] { "available", "rented" }.Contains(model.Status))
        {
            ModelState.AddModelError(nameof(CarFormViewModel.Status), "Status tidak valid.");
        }

        if (model.PricePerDay < 0)
        {
            ModelState.AddModelError(nameof(CarFormViewModel.PricePerDay), "Tarif harian tidak boleh negatif.");
        }

        if (model.Hp < 1)
        {
            ModelState.AddModelError(nameof(CarFormViewModel.Hp), "Daya mesin minimal 1 BHP.");
        }

        if (model.TopSpeed < 1)
        {
            ModelState.AddModelError(nameof(CarFormViewModel.TopSpeed), "Kecepatan maksimal minimal 1 KM/H.");
        }

        if (requireImage && model.Image is null)
        {
            ModelState.AddModelError(nameof(CarFormViewModel.Image), "Gambar kendaraan wajib diunggah.");
            return;
        }

        if (model.Image is not null)
        {
            var extension = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(CarFormViewModel.Image), "Format gambar harus JPG, PNG, atau WEBP.");
            }
            else if (model.Image.Length > MaxImageBytes)
            {
                ModelState.AddModelError(nameof(CarFormViewModel.Image), "Ukuran gambar maksimal 2MB.");
            }
        }
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var directory = Path.Combine(_environment.WebRootPath ?? string.Empty, "uploads", "cars");
        Directory.CreateDirectory(directory);

        await using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }

    private void DeleteImage(string? imageName)
    {
        if (string.IsNullOrEmpty(imageName))
        {
            return;
        }

        var path = Path.Combine(_environment.WebRootPath ?? string.Empty, "uploads", "cars", imageName);
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
    }
}
