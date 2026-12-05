using KoperasiAPI.Data;
using KoperasiAPI.DTOs;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/shu")]
[Authorize(Roles = "Admin,Staf")]
public class ShuController : ControllerBase
{
    private readonly AppDbContext _db;

    public ShuController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/shu?tahunBuku=2026
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? tahunBuku)
    {
        var query = _db.PembagianShu
            .Include(s => s.Anggota)
            .AsQueryable();

        if (tahunBuku.HasValue)
            query = query.Where(s => s.TahunBuku == tahunBuku.Value);

        var data = await query
            .OrderByDescending(s => s.TahunBuku)
            .ThenByDescending(s => s.TotalShuDiterima)
            .Select(s => new
            {
                s.Id,
                s.TahunBuku,
                s.AnggotaId,
                noAnggota = s.Anggota.NoAnggota,
                namaAnggota = s.Anggota.NamaLengkap,
                s.TotalSimpananModal,
                s.IndeksSahamPersen,
                s.ShuJasaModal,
                s.ShuJasaUsaha,
                s.TotalShuDiterima,
                s.Status,
                s.TanggalHitung
            })
            .ToListAsync();

        return Ok(data);
    }

    // POST: api/shu/hitung (Hitung Indeks Saham & Pembagian SHU untuk semua anggota aktif)
    [Authorize(Roles = "Admin")]
    [HttpPost("hitung")]
    public async Task<IActionResult> HitungShu([FromBody] HitungShuRequest req)
    {
        bool sudahDibagikan = await _db.PembagianShu
            .AnyAsync(s => s.TahunBuku == req.TahunBuku && s.Status == "Dibagikan");

        if (sudahDibagikan)
            return BadRequest(new { pesan = $"SHU tahun buku {req.TahunBuku} sudah berstatus Dibagikan dan tidak dapat dihitung ulang." });

        var anggotaAktif = await _db.Anggota
            .Where(a => a.Status == "Aktif")
            .Include(a => a.DaftarRekening).ThenInclude(r => r.ProdukSimpanan)
            .ToListAsync();

        if (!anggotaAktif.Any())
            return BadRequest(new { pesan = "Belum ada anggota aktif untuk dihitung SHU-nya." });

        var awalTahun = new DateTime(req.TahunBuku, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var akhirTahun = new DateTime(req.TahunBuku + 1, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Total kontribusi bunga pinjaman per anggota selama tahun buku
        var kontribusiBungaPerAnggota = await _db.AngsuranPinjaman
            .Where(a => a.TanggalBayar >= awalTahun && a.TanggalBayar < akhirTahun)
            .GroupBy(a => a.Pinjaman.AnggotaId)
            .Select(g => new { AnggotaId = g.Key, TotalBunga = g.Sum(x => x.BayarBunga) })
            .ToDictionaryAsync(x => x.AnggotaId, x => x.TotalBunga);

        var modalPerAnggota = anggotaAktif.ToDictionary(
            a => a.Id,
            a => a.DaftarRekening
                .Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Anggota")
                .Sum(r => r.Saldo)
        );

        decimal totalModalKoperasi = modalPerAnggota.Values.Sum();
        decimal totalBungaKoperasi = kontribusiBungaPerAnggota.Values.Sum();

        await using var trx = await _db.Database.BeginTransactionAsync();
        try
        {
            // Hapus perhitungan draft tahun yang sama jika dihitung ulang
            var dataLama = await _db.PembagianShu
                .Where(s => s.TahunBuku == req.TahunBuku && s.Status == "Dihitung")
                .ToListAsync();
            if (dataLama.Any())
                _db.PembagianShu.RemoveRange(dataLama);

            var hasilBaru = new List<PembagianShu>();
            foreach (var anggota in anggotaAktif)
            {
                decimal modal = modalPerAnggota[anggota.Id];
                decimal bunga = kontribusiBungaPerAnggota.GetValueOrDefault(anggota.Id, 0);

                decimal indeksSaham = totalModalKoperasi > 0
                    ? Math.Round((modal / totalModalKoperasi) * 100m, 4)
                    : 0;

                decimal shuModal = totalModalKoperasi > 0
                    ? Math.Round((modal / totalModalKoperasi) * req.TotalShuJasaModal, 2)
                    : 0;

                decimal shuUsaha = totalBungaKoperasi > 0
                    ? Math.Round((bunga / totalBungaKoperasi) * req.TotalShuJasaUsaha, 2)
                    : 0;

                hasilBaru.Add(new PembagianShu
                {
                    TahunBuku = req.TahunBuku,
                    AnggotaId = anggota.Id,
                    TotalSimpananModal = modal,
                    IndeksSahamPersen = indeksSaham,
                    ShuJasaModal = shuModal,
                    ShuJasaUsaha = shuUsaha,
                    TotalShuDiterima = shuModal + shuUsaha,
                    Status = "Dihitung",
                    TanggalHitung = DateTime.UtcNow
                });
            }

            _db.PembagianShu.AddRange(hasilBaru);
            await _db.SaveChangesAsync();
            await trx.CommitAsync();

            return Ok(new
            {
                pesan = $"Perhitungan Indeks Saham & SHU Tahun {req.TahunBuku} berhasil!",
                tahunBuku = req.TahunBuku,
                jumlahAnggota = hasilBaru.Count,
                totalModalKoperasi,
                totalBungaUsahaKoperasi = totalBungaKoperasi,
                totalShuDialokasikan = hasilBaru.Sum(x => x.TotalShuDiterima)
            });
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    // PUT: api/shu/{tahunBuku}/bagikan
    [Authorize(Roles = "Admin")]
    [HttpPut("{tahunBuku:int}/bagikan")]
    public async Task<IActionResult> TandaiDibagikan(int tahunBuku)
    {
        var daftarShu = await _db.PembagianShu
            .Where(s => s.TahunBuku == tahunBuku && s.Status == "Dihitung")
            .ToListAsync();

        if (!daftarShu.Any())
            return NotFound(new { pesan = $"Tidak ada data SHU berstatus 'Dihitung' untuk tahun {tahunBuku}." });

        foreach (var item in daftarShu)
            item.Status = "Dibagikan";

        await _db.SaveChangesAsync();
        return Ok(new { pesan = $"SHU Tahun {tahunBuku} resmi ditandai sebagai Dibagikan ({daftarShu.Count} anggota)." });
    }
}