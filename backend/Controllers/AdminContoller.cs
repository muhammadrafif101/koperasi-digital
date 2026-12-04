using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin,Staf")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/admin/dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var totalAnggotaAktif = await _db.Anggota.CountAsync(a => a.Status == "Aktif");
        var totalAnggotaMenunggu = await _db.Anggota.CountAsync(a => a.Status == "Menunggu");

        var totalSimpananAnggota = await _db.RekeningSimpanan
            .Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Anggota")
            .SumAsync(r => (decimal?)r.Saldo) ?? 0;

        var totalSimpananUmum = await _db.RekeningSimpanan
            .Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Umum")
            .SumAsync(r => (decimal?)r.Saldo) ?? 0;

        var totalPinjamanAktif = await _db.Pinjaman.CountAsync(p => p.Status == "Aktif");
        var totalPengajuanMenunggu = await _db.Pinjaman.CountAsync(p => p.Status == "Menunggu");
        var totalSisaPokokPinjaman = await _db.Pinjaman
            .Where(p => p.Status == "Aktif")
            .SumAsync(p => (decimal?)p.SisaPokok) ?? 0;

        return Ok(new
        {
            totalAnggotaAktif,
            totalAnggotaMenunggu,
            totalSimpananAnggota,
            totalSimpananUmum,
            totalDanaKelolaan = totalSimpananAnggota + totalSimpananUmum,
            totalPinjamanAktif,
            totalPengajuanMenunggu,
            totalSisaPokokPinjaman
        });
    }

    // PUT: api/admin/profil
    [Authorize(Roles = "Admin")]
    [HttpPut("profil")]
    public async Task<IActionResult> UpdateProfil([FromBody] UpdateProfilRequest req)
    {
        var profil = await _db.ProfilKoperasi.FirstOrDefaultAsync();
        if (profil == null)
            return NotFound(new { pesan = "Data profil koperasi tidak ditemukan." });

        profil.NamaKoperasi = req.NamaKoperasi.Trim();
        profil.Tagline = req.Tagline.Trim();
        profil.TentangKami = req.TentangKami.Trim();
        profil.Alamat = req.Alamat.Trim();
        profil.NoTelepon = req.NoTelepon.Trim();
        profil.Email = req.Email.Trim();
        profil.JamOperasional = req.JamOperasional.Trim();
        profil.DiperbaruiPada = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { pesan = "Profil koperasi berhasil diperbarui.", data = profil });
    }
}