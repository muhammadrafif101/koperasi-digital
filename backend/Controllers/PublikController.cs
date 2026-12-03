using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/publik")]
public class PublikController : ControllerBase
{
    private readonly AppDbContext _db;

    // Dependency Injection: .NET otomatis menyuntikkan koneksi DB ke controller ini
    public PublikController(AppDbContext db)
    {
        _db = db;
    }

    // 1. GET: api/publik/profil
    [HttpGet("profil")]
    public async Task<IActionResult> GetProfil()
    {
        var profil = await _db.ProfilKoperasi.FirstOrDefaultAsync();
        if (profil == null)
            return NotFound(new { pesan = "Profil koperasi belum diatur." });

        return Ok(profil);
    }

    // 2. GET: api/publik/produk
    [HttpGet("produk")]
    public async Task<IActionResult> GetProduk()
    {
        var simpanan = await _db.ProdukSimpanan
            .Where(p => p.Aktif)
            .OrderBy(p => p.Id)
            .ToListAsync();

        var pinjaman = await _db.ProdukPinjaman
            .Where(p => p.Aktif)
            .OrderBy(p => p.Id)
            .ToListAsync();

        return Ok(new
        {
            simpananAnggota = simpanan.Where(s => s.Kategori == "Anggota"),
            simpananUmum = simpanan.Where(s => s.Kategori == "Umum"),
            produkPinjaman = pinjaman
        });
    }

    // 3. POST: api/publik/simulasi-pinjaman
    [HttpPost("simulasi-pinjaman")]
    public async Task<IActionResult> SimulasiPinjaman([FromBody] SimulasiPinjamanRequest req)
    {
        var produk = await _db.ProdukPinjaman
            .FirstOrDefaultAsync(p => p.Id == req.ProdukPinjamanId && p.Aktif);

        if (produk == null)
            return NotFound(new { pesan = "Produk pinjaman tidak ditemukan." });

        // Validasi aturan bisnis (Plafon & Tenor)
        if (req.JumlahPokok < produk.PlafonMin || req.JumlahPokok > produk.PlafonMax)
            return BadRequest(new
            {
                pesan = $"Jumlah pinjaman untuk {produk.Nama} harus antara Rp {produk.PlafonMin:N0} s/d Rp {produk.PlafonMax:N0}."
            });

        if (req.TenorBulan > produk.TenorMaxBulan)
            return BadRequest(new
            {
                pesan = $"Tenor maksimal untuk {produk.Nama} adalah {produk.TenorMaxBulan} bulan."
            });

        decimal angsuranPokok = Math.Round(req.JumlahPokok / req.TenorBulan, 2);

        if (produk.TipeBunga.Equals("Flat", StringComparison.OrdinalIgnoreCase))
        {
            decimal angsuranBunga = Math.Round(req.JumlahPokok * (produk.BungaPersen / 100m), 2);
            decimal totalAngsuranBulanan = angsuranPokok + angsuranBunga;
            decimal totalBunga = angsuranBunga * req.TenorBulan;
            decimal totalBayar = req.JumlahPokok + totalBunga;

            return Ok(new
            {
                namaProduk = produk.Nama,
                tipeBunga = produk.TipeBunga,
                bungaPersenPerBulan = produk.BungaPersen,
                jumlahPokok = req.JumlahPokok,
                tenorBulan = req.TenorBulan,
                angsuranPokokPerBulan = angsuranPokok,
                angsuranBungaPerBulan = angsuranBunga,
                totalAngsuranPerBulan = totalAngsuranBulanan,
                totalBunga,
                totalBayar
            });
        }
        else
        {
            // Perhitungan Bunga Menurun (dihitung dari sisa pokok tiap bulan)
            decimal sisaPokok = req.JumlahPokok;
            decimal totalBunga = 0;
            decimal bungaBulanPertama = 0;
            decimal bungaBulanTerakhir = 0;

            for (int bulan = 1; bulan <= req.TenorBulan; bulan++)
            {
                decimal bungaBulanIni = Math.Round(sisaPokok * (produk.BungaPersen / 100m), 2);
                if (bulan == 1) bungaBulanPertama = bungaBulanIni;
                if (bulan == req.TenorBulan) bungaBulanTerakhir = bungaBulanIni;
                totalBunga += bungaBulanIni;
                sisaPokok -= angsuranPokok;
            }

            return Ok(new
            {
                namaProduk = produk.Nama,
                tipeBunga = produk.TipeBunga,
                bungaPersenPerBulan = produk.BungaPersen,
                jumlahPokok = req.JumlahPokok,
                tenorBulan = req.TenorBulan,
                angsuranPokokPerBulan = angsuranPokok,
                angsuranBulanPertama = angsuranPokok + bungaBulanPertama,
                angsuranBulanTerakhir = angsuranPokok + bungaBulanTerakhir,
                totalBunga,
                totalBayar = req.JumlahPokok + totalBunga
            });
        }
    }
}