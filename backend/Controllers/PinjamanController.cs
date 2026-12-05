using System.Security.Claims;
using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/pinjaman")]
[Authorize(Roles = "Admin,Staf")]
public class PinjamanController : ControllerBase
{
    private readonly AppDbContext _db;

    public PinjamanController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/pinjaman?status=
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        var query = _db.Pinjaman
            .Include(p => p.Anggota)
            .Include(p => p.ProdukPinjaman)
            .Include(p => p.DaftarAngsuran)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.Status == status);

        var data = await query
            .OrderByDescending(p => p.TanggalPengajuan)
            .Select(p => new
            {
                p.Id,
                p.NoPinjaman,
                p.AnggotaId,
                noAnggota = p.Anggota.NoAnggota,
                namaAnggota = p.Anggota.NamaLengkap,
                namaProduk = p.ProdukPinjaman.Nama,
                tipeBunga = p.ProdukPinjaman.TipeBunga,
                p.JumlahPokok,
                p.BungaPersen,
                p.TenorBulan,
                p.AngsuranPokokPerBulan,
                p.AngsuranBungaPerBulan,
                p.TotalAngsuranPerBulan,
                p.SisaPokok,
                p.TujuanPinjaman,
                p.JenisAgunan,
                p.KeteranganAgunan,
                p.NilaiTaksiranAgunan,
                p.Status,
                p.Kolektibilitas,
                labelKolektibilitas = LabelKolektibilitas(p.Kolektibilitas),
                jumlahAngsuranMasuk = p.DaftarAngsuran.Count,
                p.TanggalPengajuan,
                p.TanggalDisetujui,
                p.TanggalJatuhTempoBerikutnya
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/pinjaman/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Pinjaman
            .Include(x => x.Anggota)
            .Include(x => x.ProdukPinjaman)
            .Include(x => x.DaftarAngsuran)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null)
            return NotFound(new { pesan = "Data pinjaman tidak ditemukan." });

        return Ok(new
        {
            p.Id,
            p.NoPinjaman,
            noAnggota = p.Anggota.NoAnggota,
            namaAnggota = p.Anggota.NamaLengkap,
            namaProduk = p.ProdukPinjaman.Nama,
            p.JumlahPokok,
            p.BungaPersen,
            p.TenorBulan,
            p.AngsuranPokokPerBulan,
            p.AngsuranBungaPerBulan,
            p.TotalAngsuranPerBulan,
            p.SisaPokok,
            p.TujuanPinjaman,
            p.JenisAgunan,
            p.KeteranganAgunan,
            p.NilaiTaksiranAgunan,
            p.Status,
            p.Kolektibilitas,
            labelKolektibilitas = LabelKolektibilitas(p.Kolektibilitas),
            p.TanggalPengajuan,
            p.TanggalDisetujui,
            p.TanggalJatuhTempoBerikutnya,
            riwayatAngsuran = p.DaftarAngsuran
                .OrderBy(a => a.AngsuranKe)
                .Select(a => new
                {
                    a.Id,
                    a.NoKwitansi,
                    a.AngsuranKe,
                    a.BayarPokok,
                    a.BayarBunga,
                    a.BayarDenda,
                    a.TotalBayar,
                    a.SisaPokokSesudah,
                    a.TanggalBayar,
                    a.Keterangan
                })
        });
    }

    // POST: api/pinjaman/{id}/setujui
    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/setujui")]
    public async Task<IActionResult> SetujuiPinjaman(int id)
    {
        var pinjaman = await _db.Pinjaman.FindAsync(id);
        if (pinjaman == null)
            return NotFound(new { pesan = "Pengajuan pinjaman tidak ditemukan." });

        if (pinjaman.Status != "Menunggu")
            return BadRequest(new { pesan = $"Pinjaman berstatus '{pinjaman.Status}', tidak dapat disetujui lagi." });

        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var now = DateTime.UtcNow;

        pinjaman.Status = "Aktif";
        pinjaman.TanggalDisetujui = now;
        pinjaman.DisetujuiOlehPenggunaId = adminId;
        pinjaman.TanggalJatuhTempoBerikutnya = now.AddMonths(1);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            pesan = $"Pinjaman {pinjaman.NoPinjaman} berhasil disetujui dan berstatus Aktif.",
            pinjaman.NoPinjaman,
            pinjaman.Status,
            pinjaman.TanggalJatuhTempoBerikutnya
        });
    }

    // POST: api/pinjaman/{id}/tolak
    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/tolak")]
    public async Task<IActionResult> TolakPinjaman(int id)
    {
        var pinjaman = await _db.Pinjaman.FindAsync(id);
        if (pinjaman == null)
            return NotFound(new { pesan = "Pengajuan pinjaman tidak ditemukan." });

        if (pinjaman.Status != "Menunggu")
            return BadRequest(new { pesan = $"Pinjaman berstatus '{pinjaman.Status}', tidak dapat ditolak." });

        pinjaman.Status = "Ditolak";
        await _db.SaveChangesAsync();

        return Ok(new { pesan = $"Pengajuan pinjaman {pinjaman.NoPinjaman} telah ditolak." });
    }

    // POST: api/pinjaman/{id}/angsuran (Bayar cicilan — pisah Pokok, Bunga, Denda + auto-Lunas)
    [HttpPost("{id:int}/angsuran")]
    public async Task<IActionResult> BayarAngsuran(int id, [FromBody] BayarAngsuranRequest req)
    {
        var pinjaman = await _db.Pinjaman
            .Include(p => p.DaftarAngsuran)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pinjaman == null)
            return NotFound(new { pesan = "Pinjaman tidak ditemukan." });

        if (pinjaman.Status != "Aktif")
            return BadRequest(new { pesan = $"Pinjaman berstatus '{pinjaman.Status}', tidak bisa menerima angsuran." });

        if (req.BayarPokok + req.BayarBunga + req.BayarDenda <= 0)
            return BadRequest(new { pesan = "Total pembayaran harus lebih dari Rp 0." });

        // Proteksi edge-case: jangan sampai bayar pokok melebihi sisa pokok!
        if (req.BayarPokok > pinjaman.SisaPokok)
            return BadRequest(new
            {
                pesan = $"Pembayaran pokok (Rp {req.BayarPokok:N0}) melebihi sisa pokok pinjaman (Rp {pinjaman.SisaPokok:N0})."
            });

        var petugasId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            var angsuranKe = pinjaman.DaftarAngsuran.Count + 1;
            var sisaPokokSesudah = pinjaman.SisaPokok - req.BayarPokok;
            var totalBayar = req.BayarPokok + req.BayarBunga + req.BayarDenda;

            var angsuran = new AngsuranPinjaman
            {
                NoKwitansi = $"KWT-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}",
                PinjamanId = pinjaman.Id,
                AngsuranKe = angsuranKe,
                BayarPokok = req.BayarPokok,
                BayarBunga = req.BayarBunga,
                BayarDenda = req.BayarDenda,
                TotalBayar = totalBayar,
                SisaPokokSesudah = sisaPokokSesudah,
                TanggalBayar = DateTime.UtcNow,
                DiterimaOlehPenggunaId = petugasId,
                Keterangan = req.Keterangan ?? $"Angsuran ke-{angsuranKe}"
            };

            pinjaman.SisaPokok = sisaPokokSesudah;

            if (sisaPokokSesudah == 0)
            {
                pinjaman.Status = "Lunas";
                pinjaman.TanggalJatuhTempoBerikutnya = null;
            }
            else if (pinjaman.TanggalJatuhTempoBerikutnya.HasValue)
            {
                pinjaman.TanggalJatuhTempoBerikutnya = pinjaman.TanggalJatuhTempoBerikutnya.Value.AddMonths(1);
            }

            _db.AngsuranPinjaman.Add(angsuran);
            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = pinjaman.Status == "Lunas"
                    ? "Angsuran tercatat dan pinjaman resmi LUNAS!"
                    : $"Angsuran ke-{angsuranKe} berhasil dicatat.",
                angsuran.NoKwitansi,
                angsuran.AngsuranKe,
                angsuran.TotalBayar,
                sisaPokok = pinjaman.SisaPokok,
                statusPinjaman = pinjaman.Status
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // PUT: api/pinjaman/{id}/kolektibilitas
    [HttpPut("{id:int}/kolektibilitas")]
    public async Task<IActionResult> UpdateKolektibilitas(int id, [FromBody] UpdateKolektibilitasRequest req)
    {
        var pinjaman = await _db.Pinjaman.FindAsync(id);
        if (pinjaman == null)
            return NotFound(new { pesan = "Pinjaman tidak ditemukan." });

        pinjaman.Kolektibilitas = req.Kolektibilitas;
        await _db.SaveChangesAsync();

        return Ok(new
        {
            pesan = $"Kolektibilitas pinjaman {pinjaman.NoPinjaman} diubah menjadi {req.Kolektibilitas} ({LabelKolektibilitas(req.Kolektibilitas)})."
        });
    }

    private static string LabelKolektibilitas(int kode) => kode switch
    {
        1 => "Lancar",
        2 => "Dalam Perhatian Khusus (DPK)",
        3 => "Kurang Lancar",
        4 => "Diragukan",
        5 => "Macet",
        _ => "Tidak Diketahui"
    };
}