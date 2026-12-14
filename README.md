#  Web Pro D Final Exam

## Live

**http://prestigemotors.tryasp.net** (MonsterASP.NET, Free plan, EU — deploy via WebDeploy).

HTTPS belum aktif; pada free plan sertifikat Let's Encrypt diminta lewat support ticket di Control Panel.

## Stack

| Laravel (asli) | ASP.NET Core (konversi) |
| --- | --- |
| Blade views | Razor views (`.cshtml`) |
| Eloquent + SQLite | Entity Framework Core 10 + SQLite |
| `Auth::attempt` + session | Cookie Authentication + claim |
| Middleware `admin` | `[Authorize(Roles = "admin")]` |
| `@csrf` | Anti-forgery token (`ValidateAntiForgeryToken`) |
| `with('success')` / `withErrors()` | `TempData` + `ModelState` |
| `Storage::disk('public')` | `wwwroot/uploads/cars` |
| Tailwind CDN + Alpine.js | Tetap sama (tampilan identik) |

## Menjalankan

Cara paling mudah — jalankan salah satu script penjalan (sudah mengatur PATH dotnet otomatis):

```powershell
.\run.ps1
```

atau dari Command Prompt:

```cmd
run.cmd
```

Alternatif manual (terminal yang sudah mengenali `dotnet`):

```powershell
cd "C:\DocumentsLocal\Webpro\EF234301_WebPro_FinalExam"
dotnet run
```

> Jika `dotnet` masih tidak dikenali, **tutup dan buka terminal baru** (PATH mesin sudah diperbarui saat SDK dipasang), atau jalankan
> `$env:Path += ';C:\Program Files\dotnet'` di sesi terminal saat ini.

Buka `https://localhost:<port>` atau `http://localhost:<port>` sesuai output terminal.
Database SQLite dibuat otomatis di `App_Data/prestige.db` dan di-seed saat pertama kali dijalankan.

> Jika HTTPS belum dipercaya: `dotnet dev-certs https --trust`

## Deploy ke MonsterASP.NET (command line)

Web Deploy (MSDeploy) sudah terpasang di komputer ini. Langkahnya:

1. Login ke <https://admin.monsterasp.net> → **Websites** → pilih website → **Deploy**.
2. Di kartu **Visual Studio access**, aktifkan **WebDeploy = Enabled**.
3. Catat 4 nilai: **Site** (`siteXXXXX`), **WebDeploy URL**, **Username**, dan **Password** (tombol *Show*).
4. Isi keempat nilai itu di `deploy_to_monsterasp.bat`, lalu jalankan file tersebut.

Script akan melakukan `dotnet publish` lalu `msdeploy -verb:sync` ke folder `/wwwroot` di server.
Hanya file yang berubah yang akan diunggah pada deploy berikutnya.

> `deploy_to_monsterasp.bat` berisi password dalam teks biasa — jangan di-commit atau dibagikan.
> File ini sudah masuk `.gitignore`. Dokumentasi: <https://help.monsterasp.net/websites/deploy/command-line>

## Akun demo (sama dengan seeder Laravel)

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@prestige.test` | `admin12345` |
| Customer | `customer@prestige.test` | `customer12345` |

## Rute

| Rute | Fungsi |
| --- | --- |
| `/` | Beranda + mobil unggulan + testimoni |
| `/fleet` | Katalog, pencarian, kategori, sorting, pagination |
| `/fleet/{id}` | Detail kendaraan + formulir booking |
| `/fleet/{id}/book` | Buat booking (hanya customer login) |
| `/testimonials` | Daftar testimoni + kirim testimoni |
| `/login`, `/register`, `/logout` | Autentikasi |
| `/my-bookings` | Booking saya + pembatalan |
| `/admin/dashboard` | Statistik operasional |
| `/admin/cars` | CRUD kendaraan + upload gambar |
| `/admin/bookings` | Daftar booking + ubah status (transaksi EF) |

## Catatan

- Validasi bentrok jadwal booking, aturan status kendaraan, dan perhitungan `days * price_per_day`
  mengikuti logika `BookingController` di Laravel.
- Gambar mobil disalin dari `ETS2/public/storage/cars` ke `wwwroot/uploads/cars` (ETS2 tidak diubah).
- `welcome.blade.php` (halaman bawaan Laravel) tidak ikut dikonversi karena tidak digunakan rute mana pun.
