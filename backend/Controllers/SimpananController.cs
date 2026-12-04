using System.Security.Claims;
using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/simpanan")]
[Authorize(Roles = "Admin,Staf")]
public class SimpananController : ControllerBase
{
    private readonly AppDbContext _db;

    public SimpananController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/simpanan/rekening?anggotaId=&kategori=
    [HttpGet("rekening")]
    public async Task<IActionResult> GetRekening([FromQuery] int? anggotaId, [FromQuery] string? kategori)
    {
        var query = _db.RekeningSimpanan
            .Include(r => r.Anggota)
            .Include(r => r.ProdukSimpanan)
            .AsQueryable();

        if (anggotaId.HasValue)
            query = query.Where(r => r.AnggotaId == anggotaId.Value);

        if (!string.IsNullOrWhiteSpace(kategori))
            query = query.Where(r => r.ProdukSimpanan.Kategori == kategori);

        var data = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new
            {
                r.Id,
                r.NoRekening,
                r.AnggotaId,
                noAnggota = r.Anggota.NoAnggota,
                namaAnggota = r.Anggota.NamaLengkap,
                kodeProduk = r.ProdukSimpanan.Kode,
                namaProduk = r.ProdukSimpanan.Nama,
                kategori = r.ProdukSimpanan.Kategori,
                bungaPersen = r.ProdukSimpanan.BungaPersen,
                bisaDitarik = r.ProdukSimpanan.BisaDitarik,
                saldoMinimum = r.ProdukSimpanan.SaldoMinimum,
                r.Saldo,
                r.Status,
                r.TanggalBuka
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/simpanan/transaksi?rekeningId=
    [HttpGet("transaksi")]
    public async Task<IActionResult> GetTransaksi([FromQuery] int? rekeningId)
    {
        var query = _db.TransaksiSimpanan
            .Include(t => t.RekeningSimpanan).ThenInclude(r => r.Anggota)
            .Include(t => t.RekeningSimpanan).ThenInclude(r => r.ProdukSimpanan)
            .AsQueryable();

        if (rekeningId.HasValue)
            query = query.Where(t => t.RekeningSimpananId == rekeningId.Value);

        var data = await query
            .OrderByDescending(t => t.TanggalTransaksi)
            .Take(100)
            .Select(t => new
            {
                t.Id,
                t.KodeTransaksi,
                noRekening = t.RekeningSimpanan.NoRekening,
                namaAnggota = t.RekeningSimpanan.Anggota.NamaLengkap,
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

    // POST: api/simpanan/rekening
    [HttpPost("rekening")]
    public async Task<IActionResult> BukaRekening([FromBody] BukaRekeningRequest req)
    {
        var anggota = await _db.Anggota.FindAsync(req.AnggotaId);
        if (anggota == null || anggota.Status != "Aktif")
            return BadRequest(new { pesan = "Anggota tidak ditemukan atau belum berstatus Aktif." });

        var produk = await _db.ProdukSimpanan.FindAsync(req.ProdukSimpananId);
        if (produk == null || !produk.Aktif)
            return NotFound(new { pesan = "Produk simpanan tidak ditemukan." });

        bool duplikat = await _db.RekeningSimpanan
            .AnyAsync(r => r.AnggotaId == req.AnggotaId && r.ProdukSimpananId == req.ProdukSimpananId && r.Status == "Aktif");
        if (duplikat)
            return BadRequest(new { pesan = $"Anggota sudah memiliki rekening aktif untuk {produk.Nama}." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var noRek = $"{produk.Kode}-{DateTime.UtcNow.Year}-{anggota.Id:D4}";

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            var rekening = new RekeningSimpanan
            {
                NoRekening = noRek,
                AnggotaId = anggota.Id,
                ProdukSimpananId = produk.Id,
                Saldo = req.SetoranAwal,
                Status = "Aktif",
                TanggalBuka = DateTime.UtcNow
            };
            _db.RekeningSimpanan.Add(rekening);
            await _db.SaveChangesAsync();

            if (req.SetoranAwal > 0)
            {
                _db.TransaksiSimpanan.Add(new TransaksiSimpanan
                {
                    KodeTransaksi = $"TRX-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
                    RekeningSimpananId = rekening.Id,
                    JenisTransaksi = "Setor",
                    Nominal = req.SetoranAwal,
                    SaldoSebelum = 0,
                    SaldoSesudah = req.SetoranAwal,
                    Keterangan = "Setoran awal pembukaan rekening",
                    DibuatOlehPenggunaId = userId,
                    TanggalTransaksi = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }

            await trx.CommitAsync();
            return Ok(new { pesan = "Rekening berhasil dibuka.", rekeningId = rekening.Id, noRekening = rekening.NoRekening, saldo = rekening.Saldo });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // POST: api/simpanan/transaksi (Setor / Tarik)
    [HttpPost("transaksi")]
    public async Task<IActionResult> BuatTransaksi([FromBody] TransaksiSimpananRequest req)
    {
        if (req.JenisTransaksi != "Setor" && req.JenisTransaksi != "Tarik")
            return BadRequest(new { pesan = "JenisTransaksi harus 'Setor' atau 'Tarik'." });

        var rekening = await _db.RekeningSimpanan
            .Include(r => r.ProdukSimpanan)
            .Include(r => r.Anggota)
            .FirstOrDefaultAsync(r => r.Id == req.RekeningSimpananId);

        if (rekening == null || rekening.Status != "Aktif")
            return NotFound(new { pesan = "Rekening simpanan tidak ditemukan atau sudah tutup." });

        if (req.JenisTransaksi == "Tarik")
        {
            if (!rekening.ProdukSimpanan.BisaDitarik)
                return BadRequest(new
                {
                    pesan = $"{rekening.ProdukSimpanan.Nama} tidak dapat ditarik sewaktu-waktu (hanya saat keluar keanggotaan / jatuh tempo)."
                });

            if (rekening.Saldo - req.Nominal < rekening.ProdukSimpanan.SaldoMinimum)
                return BadRequest(new
                {
                    pesan = $"Penarikan ditolak. Saldo tersisa minimal Rp {rekening.ProdukSimpanan.SaldoMinimum:N0} (saldo saat ini Rp {rekening.Saldo:N0})."
                });
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            var saldoSebelum = rekening.Saldo;
            var saldoSesudah = req.JenisTransaksi == "Setor"
                ? saldoSebelum + req.Nominal
                : saldoSebelum - req.Nominal;

            rekening.Saldo = saldoSesudah;

            var transaksi = new TransaksiSimpanan
            {
                KodeTransaksi = $"TRX-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
                RekeningSimpananId = rekening.Id,
                JenisTransaksi = req.JenisTransaksi,
                Nominal = req.Nominal,
                SaldoSebelum = saldoSebelum,
                SaldoSesudah = saldoSesudah,
                Keterangan = req.Keterangan ?? $"{req.JenisTransaksi} {rekening.ProdukSimpanan.Nama}",
                DibuatOlehPenggunaId = userId,
                TanggalTransaksi = DateTime.UtcNow
            };

            _db.TransaksiSimpanan.Add(transaksi);
            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = $"Transaksi {req.JenisTransaksi} berhasil dicatat.",
                transaksi.KodeTransaksi,
                noRekening = rekening.NoRekening,
                namaAnggota = rekening.Anggota.NamaLengkap,
                transaksi.SaldoSebelum,
                transaksi.Nominal,
                transaksi.SaldoSesudah
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // POST: api/simpanan/generate-bunga (Otomasi Bunga Bulanan Simpanan Umum)
    [Authorize(Roles = "Admin")]
    [HttpPost("generate-bunga")]
    public async Task<IActionResult> GenerateBungaBulanan([FromBody] GenerateBungaRequest? req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var daftarRekening = await _db.RekeningSimpanan
            .Include(r => r.ProdukSimpanan)
            .Where(r =>
                r.Status == "Aktif" &&
                r.ProdukSimpanan.Kategori == "Umum" &&
                r.ProdukSimpanan.BungaPersen > 0 &&
                r.Saldo >= r.ProdukSimpanan.SaldoMinimum)
            .ToListAsync();

        if (!daftarRekening.Any())
            return Ok(new { pesan = "Tidak ada rekening Simpanan Umum yang memenuhi syarat bunga.", jumlahDiproses = 0 });

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            int diproses = 0;
            decimal totalBunga = 0;
            var keterangan = string.IsNullOrWhiteSpace(req?.Keterangan)
                ? $"Bunga Bulanan {DateTime.UtcNow:MMMM yyyy}"
                : req.Keterangan.Trim();

            foreach (var rek in daftarRekening)
            {
                var bunga = Math.Round(rek.Saldo * (rek.ProdukSimpanan.BungaPersen / 100m) / 12m, 2);
                if (bunga <= 0) continue;

                var saldoSebelum = rek.Saldo;
                rek.Saldo += bunga;

                _db.TransaksiSimpanan.Add(new TransaksiSimpanan
                {
                    KodeTransaksi = $"BNG-{DateTime.UtcNow:yyyyMMddHHmmss}-{rek.Id}",
                    RekeningSimpananId = rek.Id,
                    JenisTransaksi = "Bunga",
                    Nominal = bunga,
                    SaldoSebelum = saldoSebelum,
                    SaldoSesudah = rek.Saldo,
                    Keterangan = $"{keterangan} ({rek.ProdukSimpanan.BungaPersen}%/thn)",
                    DibuatOlehPenggunaId = userId,
                    TanggalTransaksi = DateTime.UtcNow
                });

                diproses++;
                totalBunga += bunga;
            }

            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = "Generate bunga bulanan Simpanan Umum selesai!",
                jumlahRekeningDiproses = diproses,
                totalBungaDibagikan = totalBunga
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }
}