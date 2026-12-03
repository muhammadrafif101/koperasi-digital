using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // 1. POST: api/auth/register (Pendaftaran calon anggota dari Halaman Publik)
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterAnggotaRequest req)
    {
        var emailLower = req.Email.Trim().ToLower();

        if (await _db.Pengguna.AnyAsync(p => p.Email == emailLower))
            return BadRequest(new { pesan = "Email sudah terdaftar." });

        if (await _db.Anggota.AnyAsync(a => a.Nik == req.Nik.Trim()))
            return BadRequest(new { pesan = "NIK sudah terdaftar sebagai anggota." });

        // Pakai Database Transaction: kalau salah satu insert gagal, semua dibatalkan (atomic!)
        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            var pengguna = new Pengguna
            {
                Email = emailLower,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                Peran = "Anggota",
                Aktif = true,
                DibuatPada = DateTime.UtcNow
            };

            _db.Pengguna.Add(pengguna);
            await _db.SaveChangesAsync();

            var urutan = await _db.Anggota.CountAsync() + 1;
            var noAnggota = $"KOP-{DateTime.UtcNow.Year}-{urutan:D4}";

            var anggota = new Anggota
            {
                PenggunaId = pengguna.Id,
                NoAnggota = noAnggota,
                Nik = req.Nik.Trim(),
                NamaLengkap = req.NamaLengkap.Trim(),
                NoTelepon = req.NoTelepon.Trim(),
                Alamat = req.Alamat.Trim(),
                TanggalGabung = DateTime.UtcNow,
                Status = "Menunggu" // Menunggu verifikasi Admin di Dashboard
            };

            _db.Anggota.Add(anggota);
            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = "Pendaftaran berhasil! Akun Anda berstatus Menunggu verifikasi Admin.",
                noAnggota = anggota.NoAnggota,
                email = pengguna.Email,
                status = anggota.Status
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // 2. POST: api/auth/login (Untuk Admin, Staf, maupun Anggota)
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var emailLower = req.Email.Trim().ToLower();

        var pengguna = await _db.Pengguna
            .Include(p => p.Anggota)
            .FirstOrDefaultAsync(p => p.Email == emailLower);

        if (pengguna == null || !BCrypt.Net.BCrypt.Verify(req.Password, pengguna.PasswordHash))
            return Unauthorized(new { pesan = "Email atau password salah." });

        if (!pengguna.Aktif)
            return Unauthorized(new { pesan = "Akun Anda dinonaktifkan. Hubungi pengurus koperasi." });

        var token = GenerateJwtToken(pengguna);

        return Ok(new
        {
            token,
            pengguna = new
            {
                pengguna.Id,
                pengguna.Email,
                pengguna.Peran,
                anggotaId = pengguna.Anggota?.Id,
                noAnggota = pengguna.Anggota?.NoAnggota,
                namaLengkap = pengguna.Anggota?.NamaLengkap ?? "Administrator Koperasi",
                statusAnggota = pengguna.Anggota?.Status
            }
        });
    }

    // 3. GET: api/auth/me (Wajib Login — membaca identitas dari JWT Token)
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
            return Unauthorized();

        var pengguna = await _db.Pengguna
            .Include(p => p.Anggota)
            .FirstOrDefaultAsync(p => p.Id == userId);

        if (pengguna == null)
            return NotFound(new { pesan = "Pengguna tidak ditemukan." });

        return Ok(new
        {
            pengguna.Id,
            pengguna.Email,
            pengguna.Peran,
            anggota = pengguna.Anggota == null ? null : new
            {
                pengguna.Anggota.Id,
                pengguna.Anggota.NoAnggota,
                pengguna.Anggota.Nik,
                pengguna.Anggota.NamaLengkap,
                pengguna.Anggota.NoTelepon,
                pengguna.Anggota.Alamat,
                pengguna.Anggota.Status,
                pengguna.Anggota.TanggalGabung
            }
        });
    }

    private string GenerateJwtToken(Pengguna pengguna)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key belum diatur.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, pengguna.Id.ToString()),
            new(ClaimTypes.Email, pengguna.Email),
            new(ClaimTypes.Role, pengguna.Peran)
        };

        var expireMinutes = int.TryParse(_config["Jwt:ExpireMinutes"], out var m) ? m : 1440;

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}