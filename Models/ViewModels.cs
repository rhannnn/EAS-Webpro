using System.ComponentModel.DataAnnotations;

namespace FinalExam.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool Remember { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nama wajib diisi.")]
    [StringLength(255, ErrorMessage = "Nama maksimal 255 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(255, ErrorMessage = "Email maksimal 255 karakter.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password minimal 8 karakter.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password wajib diisi.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Konfirmasi password tidak cocok.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CarFormViewModel
{
    [Required(ErrorMessage = "Nama kendaraan wajib diisi.")]
    [StringLength(255, ErrorMessage = "Nama maksimal 255 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brand wajib diisi.")]
    [StringLength(255, ErrorMessage = "Brand maksimal 255 karakter.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori wajib dipilih.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tarif harian wajib diisi.")]
    public decimal PricePerDay { get; set; }

    [Required(ErrorMessage = "Daya mesin wajib diisi.")]
    public int Hp { get; set; }

    [Required(ErrorMessage = "Kecepatan maksimal wajib diisi.")]
    public int TopSpeed { get; set; }

    [Required(ErrorMessage = "Status wajib dipilih.")]
    public string Status { get; set; } = "available";

    public IFormFile? Image { get; set; }
}
