using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/anggota")]
[Authorize(Roles = "Admin,Staf")]
public class AnggotaController : ControllerBase
{
    private readonly AppDbContext _db;

    public AnggotaController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/anggota?search=&status=
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status)
    {
        var query = _db.Anggota
            .Include(a => a.Pengguna)
            .Include(a => a.DaftarRekening)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(a =>
                a.NamaLengkap.ToLower().Contains(s) ||
                a.NoAnggota.ToLower().Contains(s) ||
                a.Nik.Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status == status);

        var data = await query
            .OrderByDescending(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.NoAnggota,
                a.Nik,
                a.NamaLengkap,
                email = a.Pengguna != null ? a.Pengguna.Email : null,
                a.NoTelepon,
                a.Alamat,
                a.Status,
                a.TanggalGabung,
                totalSimpanan = a.DaftarRekening.Where(r => r.Status == "Aktif").Sum(r => r.Saldo)
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/anggota/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var anggota = await _db.Anggota
            .Include(a => a.Pengguna)
            .Include(a => a.DaftarRekening).ThenInclude(r => r.ProdukSimpanan)
            .Include(a => a.DaftarPinjaman).ThenInclude(p => p.ProdukPinjaman)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (anggota == null)
            return NotFound(new { pesan = "Anggota tidak ditemukan." });

        return Ok(new
        {
            anggota.Id,
            anggota.NoAnggota,
            anggota.Nik,
            anggota.NamaLengkap,
            email = anggota.Pengguna?.Email,
            anggota.NoTelepon,
            anggota.Alamat,
            anggota.Status,
            anggota.TanggalGabung,
            rekeningSimpanan = anggota.DaftarRekening.Select(r => new
            {
                r.Id,
                r.NoRekening,
                kodeProduk = r.ProdukSimpanan.Kode,
                namaProduk = r.ProdukSimpanan.Nama,
                kategori = r.ProdukSimpanan.Kategori,
                r.Saldo,
                r.Status
            }),
            pinjaman = anggota.DaftarPinjaman.Select(p => new
            {
                p.Id,
                p.NoPinjaman,
                namaProduk = p.ProdukPinjaman.Nama,
                p.JumlahPokok,
                p.SisaPokok,
                p.Status,
                p.Kolektibilitas
            })
        });
    }

    // PUT: api/anggota/{id}/aktivasi (Otomatis buka rekening SP, SW, SU)
    [HttpPut("{id:int}/aktivasi")]
    public async Task<IActionResult> AktivasiAnggota(int id)
    {
        var anggota = await _db.Anggota
            .Include(a => a.DaftarRekening)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (anggota == null)
            return NotFound(new { pesan = "Anggota tidak ditemukan." });

        if (anggota.Status == "Aktif")
            return BadRequest(new { pesan = "Anggota ini sudah berstatus Aktif." });

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            anggota.Status = "Aktif";

            var produkDefault = await _db.ProdukSimpanan
                .Where(p => new[] { "SP", "SW", "SU" }.Contains(p.Kode) && p.Aktif)
                .ToListAsync();

            var rekeningBaru = new List<string>();
            foreach (var produk in produkDefault)
            {
                bool sudahPunya = anggota.DaftarRekening.Any(r => r.ProdukSimpananId == produk.Id);
                if (!sudahPunya)
                {
                    var noRek = $"{produk.Kode}-{DateTime.UtcNow.Year}-{anggota.Id:D4}";
                    _db.RekeningSimpanan.Add(new RekeningSimpanan
                    {
                        NoRekening = noRek,
                        AnggotaId = anggota.Id,
                        ProdukSimpananId = produk.Id,
                        Saldo = 0,
                        Status = "Aktif",
                        TanggalBuka = DateTime.UtcNow
                    });
                    rekeningBaru.Add($"{produk.Nama} ({noRek})");
                }
            }

            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = $"Anggota {anggota.NamaLengkap} berhasil diaktifkan!",
                noAnggota = anggota.NoAnggota,
                rekeningOtomatisDibuat = rekeningBaru
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // PUT: api/anggota/{id}/status
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UbahStatus(int id, [FromBody] UbahStatusAnggotaRequest req)
    {
        if (req.Status != "Aktif" && req.Status != "Keluar")
            return BadRequest(new { pesan = "Status harus 'Aktif' atau 'Keluar'." });

        var anggota = await _db.Anggota.FindAsync(id);
        if (anggota == null)
            return NotFound(new { pesan = "Anggota tidak ditemukan." });

        anggota.Status = req.Status;
        await _db.SaveChangesAsync();

        return Ok(new { pesan = $"Status anggota diperbarui menjadi {anggota.Status}." });
    }
}