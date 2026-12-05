using System.Security.Claims;
using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/portal")]
[Authorize(Roles = "Anggota")]
public class PortalAnggotaController : ControllerBase
{
    private readonly AppDbContext _db;

    public PortalAnggotaController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/portal/ringkasan (Dashboard pribadi Anggota)
    [HttpGet("ringkasan")]
    public async Task<IActionResult> GetRingkasan()
    {
        var anggota = await GetAnggotaLoginAsync();
        if (anggota == null)
            return NotFound(new { pesan = "Profil anggota tidak ditemukan." });

        var totalSimpananModal = anggota.DaftarRekening
            .Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Anggota")
            .Sum(r => r.Saldo);

        var totalSimpananUmum = anggota.DaftarRekening
            .Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Umum")
            .Sum(r => r.Saldo);

        return Ok(new
        {
            profil = new
            {
                anggota.Id,
                anggota.NoAnggota,
                anggota.Nik,
                anggota.NamaLengkap,
                anggota.NoTelepon,
                anggota.Alamat,
                anggota.Status,
                anggota.TanggalGabung
            },
            ringkasanSaldo = new
            {
                totalSimpananModal,
                totalSimpananUmum,
                totalSemuaSimpanan = totalSimpananModal + totalSimpananUmum,
                totalSisaPinjaman = anggota.DaftarPinjaman
                    .Where(p => p.Status == "Aktif")
                    .Sum(p => p.SisaPokok)
            },
            rekeningSimpanan = anggota.DaftarRekening.Select(r => new
            {
                r.Id,
                r.NoRekening,
                kodeProduk = r.ProdukSimpanan.Kode,
                namaProduk = r.ProdukSimpanan.Nama,
                kategori = r.ProdukSimpanan.Kategori,
                bungaPersen = r.ProdukSimpanan.BungaPersen,
                bisaDitarik = r.ProdukSimpanan.BisaDitarik,
                r.Saldo,
                r.Status
            }),
            daftarPinjaman = anggota.DaftarPinjaman
                .OrderByDescending(p => p.TanggalPengajuan)
                .Select(p => new
                {
                    p.Id,
                    p.NoPinjaman,
                    namaProduk = p.ProdukPinjaman.Nama,
                    p.JumlahPokok,
                    p.BungaPersen,
                    p.TenorBulan,
                    p.TotalAngsuranPerBulan,
                    p.SisaPokok,
                    p.TujuanPinjaman,
                    p.JenisAgunan,
                    p.Status,
                    p.Kolektibilitas,
                    p.TanggalPengajuan,
                    p.TanggalJatuhTempoBerikutnya
                }),
            riwayatShu = anggota.DaftarShu
                .OrderByDescending(s => s.TahunBuku)
                .Select(s => new
                {
                    s.TahunBuku,
                    s.TotalSimpananModal,
                    s.IndeksSahamPersen,
                    s.ShuJasaModal,
                    s.ShuJasaUsaha,
                    s.TotalShuDiterima,
                    s.Status
                })
        });
    }

    // GET: api/portal/mutasi?rekeningId=
    [HttpGet("mutasi")]
    public async Task<IActionResult> GetMutasi([FromQuery] int? rekeningId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var anggota = await _db.Anggota.FirstOrDefaultAsync(a => a.PenggunaId == userId);
        if (anggota == null)
            return NotFound(new { pesan = "Profil anggota tidak ditemukan." });

        var query = _db.TransaksiSimpanan
            .Include(t => t.RekeningSimpanan).ThenInclude(r => r.ProdukSimpanan)
            .Where(t => t.RekeningSimpanan.AnggotaId == anggota.Id);

        if (rekeningId.HasValue)
            query = query.Where(t => t.RekeningSimpananId == rekeningId.Value);

        var data = await query
            .OrderByDescending(t => t.TanggalTransaksi)
            .Take(50)
            .Select(t => new
            {
                t.Id,
                t.KodeTransaksi,
                noRekening = t.RekeningSimpanan.NoRekening,
                namaProduk = t.RekeningSimpanan.ProdukSimpanan.Nama,
                t.JenisTransaksi,
                t.Nominal,
                t.SaldoSebelum,
                t.SaldoSesudah,
                t.Keterangan,
                t.TanggalTransaksi
            })
            .ToListAsync();

        return Ok(data);
    }

    // POST: api/portal/ajukan-pinjaman (Anggota mengajukan pinjaman dari Portal)
    [HttpPost("ajukan-pinjaman")]
    public async Task<IActionResult> AjukanPinjaman([FromBody] AjukanPinjamanRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var anggota = await _db.Anggota.FirstOrDefaultAsync(a => a.PenggunaId == userId);
        if (anggota == null)
            return NotFound(new { pesan = "Profil anggota tidak ditemukan." });

        if (anggota.Status != "Aktif")
            return BadRequest(new { pesan = "Hanya anggota berstatus Aktif yang dapat mengajukan pinjaman." });

        var produk = await _db.ProdukPinjaman.FirstOrDefaultAsync(p => p.Id == req.ProdukPinjamanId && p.Aktif);
        if (produk == null)
            return NotFound(new { pesan = "Produk pinjaman tidak ditemukan." });

        if (req.JumlahPokok < produk.PlafonMin || req.JumlahPokok > produk.PlafonMax)
            return BadRequest(new
            {
                pesan = $"Jumlah pinjaman {produk.Nama} harus antara Rp {produk.PlafonMin:N0} s/d Rp {produk.PlafonMax:N0}."
            });

        if (req.TenorBulan > produk.TenorMaxBulan)
            return BadRequest(new { pesan = $"Tenor maksimal untuk {produk.Nama} adalah {produk.TenorMaxBulan} bulan." });

        var angsuranPokok = Math.Round(req.JumlahPokok / req.TenorBulan, 2);
        var angsuranBunga = Math.Round(req.JumlahPokok * (produk.BungaPersen / 100m), 2);
        var totalAngsuran = angsuranPokok + angsuranBunga;

        var pinjaman = new Pinjaman
        {
            NoPinjaman = $"PNJ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
            AnggotaId = anggota.Id,
            ProdukPinjamanId = produk.Id,
            JumlahPokok = req.JumlahPokok,
            BungaPersen = produk.BungaPersen,
            TenorBulan = req.TenorBulan,
            AngsuranPokokPerBulan = angsuranPokok,
            AngsuranBungaPerBulan = angsuranBunga,
            TotalAngsuranPerBulan = totalAngsuran,
            SisaPokok = req.JumlahPokok,
            TujuanPinjaman = req.TujuanPinjaman.Trim(),
            JenisAgunan = string.IsNullOrWhiteSpace(req.JenisAgunan) ? "Tanpa Agunan" : req.JenisAgunan.Trim(),
            KeteranganAgunan = req.KeteranganAgunan?.Trim(),
            NilaiTaksiranAgunan = req.NilaiTaksiranAgunan,
            Status = "Menunggu",
            Kolektibilitas = 1,
            TanggalPengajuan = DateTime.UtcNow
        };

        _db.Pinjaman.Add(pinjaman);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            pesan = "Pengajuan pinjaman berhasil dikirim dan menunggu persetujuan Admin.",
            pinjaman.Id,
            pinjaman.NoPinjaman,
            pinjaman.TotalAngsuranPerBulan,
            pinjaman.Status
        });
    }

    private async Task<Anggota?> GetAnggotaLoginAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _db.Anggota
            .Include(a => a.DaftarRekening).ThenInclude(r => r.ProdukSimpanan)
            .Include(a => a.DaftarPinjaman).ThenInclude(p => p.ProdukPinjaman)
            .Include(a => a.DaftarShu)
            .FirstOrDefaultAsync(a => a.PenggunaId == userId);
    }
}