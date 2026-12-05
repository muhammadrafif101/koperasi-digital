using System.Globalization;
using System.Security.Claims;
using KoperasiAPI.Data;
using KoperasiAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Controllers;

[ApiController]
[Route("api/laporan")]
[Authorize(Roles = "Admin,Staf")]
public class LaporanController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly LaporanExportService _export;
    private static readonly CultureInfo IdCulture = new("id-ID");

    public LaporanController(AppDbContext db, LaporanExportService export)
    {
        _db = db;
        _export = export;
    }

    // =========================================================================
    // 1. LAPORAN DAFTAR ANGGOTA (JSON / EXCEL / PDF)
    // =========================================================================

    [HttpGet("anggota")]
    public async Task<IActionResult> LaporanAnggotaJson(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] DateTime? dariTanggal,
        [FromQuery] DateTime? sampaiTanggal,
        [FromQuery] string? sortBy = "id",
        [FromQuery] string? sortDir = "asc")
    {
        var data = await QueryLaporanAnggota(search, status, dariTanggal, sampaiTanggal, sortBy, sortDir);
        return Ok(new
        {
            judul = "Daftar Anggota",
            totalData = data.Count,
            totalSeluruhSimpanan = data.Sum(x => x.TotalSimpanan),
            data
        });
    }

    [HttpGet("anggota/excel")]
    public async Task<IActionResult> LaporanAnggotaExcel(
        [FromQuery] string? search, [FromQuery] string? status,
        [FromQuery] DateTime? dariTanggal, [FromQuery] DateTime? sampaiTanggal,
        [FromQuery] string? sortBy = "id", [FromQuery] string? sortDir = "asc")
    {
        var req = await BuildExportAnggota(search, status, dariTanggal, sampaiTanggal, sortBy, sortDir);
        var bytes = _export.BuatExcel(req);
        var fileName = $"daftar_anggota_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet("anggota/pdf")]
    public async Task<IActionResult> LaporanAnggotaPdf(
        [FromQuery] string? search, [FromQuery] string? status,
        [FromQuery] DateTime? dariTanggal, [FromQuery] DateTime? sampaiTanggal,
        [FromQuery] string? sortBy = "id", [FromQuery] string? sortDir = "asc")
    {
        var req = await BuildExportAnggota(search, status, dariTanggal, sampaiTanggal, sortBy, sortDir);
        var bytes = _export.BuatPdf(req);
        var fileName = $"daftar_anggota_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.pdf";
        return File(bytes, "application/pdf", fileName);
    }

    // =========================================================================
    // 2. LAPORAN TRANSAKSI SIMPANAN (JSON / EXCEL / PDF)
    // =========================================================================

    [HttpGet("simpanan")]
    public async Task<IActionResult> LaporanSimpananJson(
        [FromQuery] string? kategori,
        [FromQuery] string? jenisTransaksi,
        [FromQuery] DateTime? dariTanggal,
        [FromQuery] DateTime? sampaiTanggal)
    {
        var data = await QueryLaporanSimpanan(kategori, jenisTransaksi, dariTanggal, sampaiTanggal);
        return Ok(new
        {
            judul = "Laporan Transaksi Simpanan",
            totalData = data.Count,
            totalSetor = data.Where(x => x.JenisTransaksi == "Setor").Sum(x => x.Nominal),
            totalTarik = data.Where(x => x.JenisTransaksi == "Tarik").Sum(x => x.Nominal),
            totalBunga = data.Where(x => x.JenisTransaksi == "Bunga").Sum(x => x.Nominal),
            data
        });
    }

    [HttpGet("simpanan/excel")]
    public async Task<IActionResult> LaporanSimpananExcel(
        [FromQuery] string? kategori, [FromQuery] string? jenisTransaksi,
        [FromQuery] DateTime? dariTanggal, [FromQuery] DateTime? sampaiTanggal)
    {
        var req = await BuildExportSimpanan(kategori, jenisTransaksi, dariTanggal, sampaiTanggal);
        var bytes = _export.BuatExcel(req);
        var fileName = $"laporan_simpanan_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet("simpanan/pdf")]
    public async Task<IActionResult> LaporanSimpananPdf(
        [FromQuery] string? kategori, [FromQuery] string? jenisTransaksi,
        [FromQuery] DateTime? dariTanggal, [FromQuery] DateTime? sampaiTanggal)
    {
        var req = await BuildExportSimpanan(kategori, jenisTransaksi, dariTanggal, sampaiTanggal);
        var bytes = _export.BuatPdf(req);
        var fileName = $"laporan_simpanan_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.pdf";
        return File(bytes, "application/pdf", fileName);
    }

    // =========================================================================
    // 3. LAPORAN PINJAMAN & KOLEKTIBILITAS (JSON / EXCEL / PDF)
    // =========================================================================

    [HttpGet("pinjaman")]
    public async Task<IActionResult> LaporanPinjamanJson(
        [FromQuery] string? status,
        [FromQuery] int? kolektibilitas)
    {
        var data = await QueryLaporanPinjaman(status, kolektibilitas);
        return Ok(new
        {
            judul = "Laporan Pinjaman & Kolektibilitas",
            totalData = data.Count,
            totalPlafon = data.Sum(x => x.JumlahPokok),
            totalSisaPokok = data.Sum(x => x.SisaPokok),
            data
        });
    }

    [HttpGet("pinjaman/excel")]
    public async Task<IActionResult> LaporanPinjamanExcel([FromQuery] string? status, [FromQuery] int? kolektibilitas)
    {
        var req = await BuildExportPinjaman(status, kolektibilitas);
        var bytes = _export.BuatExcel(req);
        var fileName = $"laporan_pinjaman_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet("pinjaman/pdf")]
    public async Task<IActionResult> LaporanPinjamanPdf([FromQuery] string? status, [FromQuery] int? kolektibilitas)
    {
        var req = await BuildExportPinjaman(status, kolektibilitas);
        var bytes = _export.BuatPdf(req);
        var fileName = $"laporan_pinjaman_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmmss}.pdf";
        return File(bytes, "application/pdf", fileName);
    }

    // =========================================================================
    // HELPER QUERY & BUILDER (Dipakai bersama oleh JSON, Excel, dan PDF!)
    // =========================================================================

    private async Task<List<AnggotaReportRow>> QueryLaporanAnggota(
        string? search, string? status, DateTime? dariTanggal, DateTime? sampaiTanggal, string? sortBy, string? sortDir)
    {
        var q = _db.Anggota
            .Include(a => a.DaftarRekening).ThenInclude(r => r.ProdukSimpanan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(a => a.NamaLengkap.ToLower().Contains(s) || a.NoAnggota.ToLower().Contains(s) || a.Nik.Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(a => a.Status == status);

        if (dariTanggal.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(dariTanggal.Value.Date, DateTimeKind.Utc);
            q = q.Where(a => a.TanggalGabung >= fromUtc);
        }

        if (sampaiTanggal.HasValue)
        {
            var toUtc = DateTime.SpecifyKind(sampaiTanggal.Value.Date.AddDays(1), DateTimeKind.Utc);
            q = q.Where(a => a.TanggalGabung < toUtc);
        }

        var list = await q.Select(a => new AnggotaReportRow
        {
            Id = a.Id,
            NoAnggota = a.NoAnggota,
            Nik = a.Nik,
            NamaLengkap = a.NamaLengkap,
            NoTelepon = a.NoTelepon,
            Alamat = a.Alamat,
            Status = a.Status,
            TanggalGabung = a.TanggalGabung,
            SimpananModal = a.DaftarRekening.Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Anggota").Sum(r => r.Saldo),
            SimpananUmum = a.DaftarRekening.Where(r => r.Status == "Aktif" && r.ProdukSimpanan.Kategori == "Umum").Sum(r => r.Saldo),
            TotalSimpanan = a.DaftarRekening.Where(r => r.Status == "Aktif").Sum(r => r.Saldo)
        }).ToListAsync();

        bool desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy?.ToLower()) switch
        {
            "noanggota" => desc ? list.OrderByDescending(x => x.NoAnggota).ToList() : list.OrderBy(x => x.NoAnggota).ToList(),
            "namalengkap" => desc ? list.OrderByDescending(x => x.NamaLengkap).ToList() : list.OrderBy(x => x.NamaLengkap).ToList(),
            "tanggalgabung" => desc ? list.OrderByDescending(x => x.TanggalGabung).ToList() : list.OrderBy(x => x.TanggalGabung).ToList(),
            "totalsimpanan" => desc ? list.OrderByDescending(x => x.TotalSimpanan).ToList() : list.OrderBy(x => x.TotalSimpanan).ToList(),
            _ => desc ? list.OrderByDescending(x => x.Id).ToList() : list.OrderBy(x => x.Id).ToList()
        };
    }

    private async Task<LaporanExportRequest> BuildExportAnggota(
        string? search, string? status, DateTime? dariTanggal, DateTime? sampaiTanggal, string? sortBy, string? sortDir)
    {
        var profil = await _db.ProfilKoperasi.FirstOrDefaultAsync();
        var data = await QueryLaporanAnggota(search, status, dariTanggal, sampaiTanggal, sortBy, sortDir);

        return new LaporanExportRequest
        {
            NamaKoperasi = profil?.NamaKoperasi ?? "KSP Sejahtera Digital",
            AlamatKoperasi = profil?.Alamat ?? "",
            JudulLaporan = "Laporan Daftar Anggota Koperasi",
            NamaSheet = "Daftar Anggota",
            PrintedBy = User.FindFirstValue(ClaimTypes.Email) ?? "Admin",
            RingkasanFilter = new()
            {
                ["Pencarian"] = string.IsNullOrWhiteSpace(search) ? "Semua" : search,
                ["Status Anggota"] = string.IsNullOrWhiteSpace(status) ? "Semua Status" : status,
                ["Range Tgl Gabung"] = FormatRange(dariTanggal, sampaiTanggal),
                ["Sorting"] = $"{sortBy ?? "id"} ({(sortDir ?? "asc").ToUpper()})"
            },
            Headers = new() { "No", "No. Anggota", "NIK", "Nama Lengkap", "Telepon", "Alamat", "Status", "Tgl Gabung", "Simp. Modal", "Simp. Umum" },
            LebarKolomPdf = new() { 0.5f, 1.3f, 1.5f, 1.8f, 1.2f, 2.2f, 0.9f, 1.1f, 1.3f, 1.3f },
            Rows = data.Select((x, idx) => new List<object?>
            {
                idx + 1, x.NoAnggota, x.Nik, x.NamaLengkap, x.NoTelepon, x.Alamat, x.Status,
                x.TanggalGabung.AddHours(7).ToString("dd/MM/yyyy"), x.SimpananModal, x.SimpananUmum
            }).ToList(),
            RingkasanFooter = new()
            {
                ["Total Anggota"] = $"{data.Count:N0} orang",
                ["Total Simpanan Modal"] = "Rp " + data.Sum(x => x.SimpananModal).ToString("N0", IdCulture),
                ["Total Simpanan Umum"] = "Rp " + data.Sum(x => x.SimpananUmum).ToString("N0", IdCulture)
            }
        };
    }

    private async Task<List<SimpananReportRow>> QueryLaporanSimpanan(
        string? kategori, string? jenisTransaksi, DateTime? dariTanggal, DateTime? sampaiTanggal)
    {
        var q = _db.TransaksiSimpanan
            .Include(t => t.RekeningSimpanan).ThenInclude(r => r.Anggota)
            .Include(t => t.RekeningSimpanan).ThenInclude(r => r.ProdukSimpanan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(kategori))
            q = q.Where(t => t.RekeningSimpanan.ProdukSimpanan.Kategori == kategori);

        if (!string.IsNullOrWhiteSpace(jenisTransaksi))
            q = q.Where(t => t.JenisTransaksi == jenisTransaksi);

        if (dariTanggal.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(dariTanggal.Value.Date, DateTimeKind.Utc);
            q = q.Where(t => t.TanggalTransaksi >= fromUtc);
        }

        if (sampaiTanggal.HasValue)
        {
            var toUtc = DateTime.SpecifyKind(sampaiTanggal.Value.Date.AddDays(1), DateTimeKind.Utc);
            q = q.Where(t => t.TanggalTransaksi < toUtc);
        }

        return await q
            .OrderByDescending(t => t.TanggalTransaksi)
            .Select(t => new SimpananReportRow
            {
                KodeTransaksi = t.KodeTransaksi,
                TanggalTransaksi = t.TanggalTransaksi,
                NoRekening = t.RekeningSimpanan.NoRekening,
                NamaAnggota = t.RekeningSimpanan.Anggota.NamaLengkap,
                NamaProduk = t.RekeningSimpanan.ProdukSimpanan.Nama,
                Kategori = t.RekeningSimpanan.ProdukSimpanan.Kategori,
                JenisTransaksi = t.JenisTransaksi,
                Nominal = t.Nominal,
                SaldoSesudah = t.SaldoSesudah,
                Keterangan = t.Keterangan ?? "-"
            }).ToListAsync();
    }

    private async Task<LaporanExportRequest> BuildExportSimpanan(
        string? kategori, string? jenisTransaksi, DateTime? dariTanggal, DateTime? sampaiTanggal)
    {
        var profil = await _db.ProfilKoperasi.FirstOrDefaultAsync();
        var data = await QueryLaporanSimpanan(kategori, jenisTransaksi, dariTanggal, sampaiTanggal);

        return new LaporanExportRequest
        {
            NamaKoperasi = profil?.NamaKoperasi ?? "KSP Sejahtera Digital",
            AlamatKoperasi = profil?.Alamat ?? "",
            JudulLaporan = "Laporan Mutasi Transaksi Simpanan",
            NamaSheet = "Transaksi Simpanan",
            PrintedBy = User.FindFirstValue(ClaimTypes.Email) ?? "Admin",
            RingkasanFilter = new()
            {
                ["Kategori"] = string.IsNullOrWhiteSpace(kategori) ? "Semua (Anggota & Umum)" : kategori,
                ["Jenis Transaksi"] = string.IsNullOrWhiteSpace(jenisTransaksi) ? "Semua" : jenisTransaksi,
                ["Periode"] = FormatRange(dariTanggal, sampaiTanggal)
            },
            Headers = new() { "No", "Tanggal", "Kode Transaksi", "No. Rekening", "Anggota", "Produk", "Jenis", "Nominal", "Saldo Akhir", "Keterangan" },
            LebarKolomPdf = new() { 0.5f, 1.3f, 1.8f, 1.3f, 1.6f, 1.4f, 0.8f, 1.2f, 1.3f, 1.8f },
            Rows = data.Select((x, idx) => new List<object?>
            {
                idx + 1, x.TanggalTransaksi.AddHours(7).ToString("dd/MM/yyyy HH:mm"), x.KodeTransaksi,
                x.NoRekening, x.NamaAnggota, $"{x.NamaProduk} ({x.Kategori})", x.JenisTransaksi,
                x.Nominal, x.SaldoSesudah, x.Keterangan
            }).ToList(),
            RingkasanFooter = new()
            {
                ["Total Setor"] = "Rp " + data.Where(x => x.JenisTransaksi == "Setor").Sum(x => x.Nominal).ToString("N0", IdCulture),
                ["Total Tarik"] = "Rp " + data.Where(x => x.JenisTransaksi == "Tarik").Sum(x => x.Nominal).ToString("N0", IdCulture),
                ["Total Bunga"] = "Rp " + data.Where(x => x.JenisTransaksi == "Bunga").Sum(x => x.Nominal).ToString("N0", IdCulture)
            }
        };
    }

    private async Task<List<PinjamanReportRow>> QueryLaporanPinjaman(string? status, int? kolektibilitas)
    {
        var q = _db.Pinjaman
            .Include(p => p.Anggota)
            .Include(p => p.ProdukPinjaman)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(p => p.Status == status);

        if (kolektibilitas.HasValue)
            q = q.Where(p => p.Kolektibilitas == kolektibilitas.Value);

        return await q
            .OrderByDescending(p => p.TanggalPengajuan)
            .Select(p => new PinjamanReportRow
            {
                NoPinjaman = p.NoPinjaman,
                NoAnggota = p.Anggota.NoAnggota,
                NamaAnggota = p.Anggota.NamaLengkap,
                NamaProduk = p.ProdukPinjaman.Nama,
                JumlahPokok = p.JumlahPokok,
                TenorBulan = p.TenorBulan,
                TotalAngsuranPerBulan = p.TotalAngsuranPerBulan,
                SisaPokok = p.SisaPokok,
                JenisAgunan = p.JenisAgunan,
                Status = p.Status,
                Kolektibilitas = p.Kolektibilitas,
                TanggalPengajuan = p.TanggalPengajuan
            }).ToListAsync();
    }

    private async Task<LaporanExportRequest> BuildExportPinjaman(string? status, int? kolektibilitas)
    {
        var profil = await _db.ProfilKoperasi.FirstOrDefaultAsync();
        var data = await QueryLaporanPinjaman(status, kolektibilitas);

        return new LaporanExportRequest
        {
            NamaKoperasi = profil?.NamaKoperasi ?? "KSP Sejahtera Digital",
            AlamatKoperasi = profil?.Alamat ?? "",
            JudulLaporan = "Laporan Pinjaman & Kolektibilitas Anggota",
            NamaSheet = "Pinjaman",
            PrintedBy = User.FindFirstValue(ClaimTypes.Email) ?? "Admin",
            RingkasanFilter = new()
            {
                ["Status Pinjaman"] = string.IsNullOrWhiteSpace(status) ? "Semua Status" : status,
                ["Kolektibilitas"] = kolektibilitas.HasValue ? $"Kol {kolektibilitas}" : "Semua Kolektibilitas (1-5)"
            },
            Headers = new() { "No", "No. Pinjaman", "Anggota", "Produk", "Plafon Pokok", "Tenor", "Angsuran/Bln", "Sisa Pokok", "Agunan", "Status", "Kol." },
            LebarKolomPdf = new() { 0.5f, 1.5f, 1.6f, 1.4f, 1.3f, 0.7f, 1.3f, 1.3f, 1.2f, 0.9f, 0.8f },
            Rows = data.Select((x, idx) => new List<object?>
            {
                idx + 1, x.NoPinjaman, $"{x.NoAnggota} - {x.NamaAnggota}", x.NamaProduk,
                x.JumlahPokok, $"{x.TenorBulan} bln", x.TotalAngsuranPerBulan, x.SisaPokok,
                x.JenisAgunan, x.Status, LabelKol(x.Kolektibilitas)
            }).ToList(),
            RingkasanFooter = new()
            {
                ["Total Pinjaman"] = $"{data.Count:N0} rekening",
                ["Total Plafon"] = "Rp " + data.Sum(x => x.JumlahPokok).ToString("N0", IdCulture),
                ["Total Sisa Pokok (Outstanding)"] = "Rp " + data.Sum(x => x.SisaPokok).ToString("N0", IdCulture)
            }
        };
    }

    private static string FormatRange(DateTime? dari, DateTime? sampai)
    {
        if (!dari.HasValue && !sampai.HasValue) return "Semua Periode";
        return $"{(dari.HasValue ? dari.Value.ToString("dd/MM/yyyy") : "-")} s/d {(sampai.HasValue ? sampai.Value.ToString("dd/MM/yyyy") : "-")}";
    }

    private static string LabelKol(int k) => k switch
    {
        1 => "1-Lancar",
        2 => "2-DPK",
        3 => "3-Kurang Lancar",
        4 => "4-Diragukan",
        5 => "5-Macet",
        _ => "-"
    };

    private class AnggotaReportRow
    {
        public int Id { get; set; }
        public string NoAnggota { get; set; } = "";
        public string Nik { get; set; } = "";
        public string NamaLengkap { get; set; } = "";
        public string NoTelepon { get; set; } = "";
        public string Alamat { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime TanggalGabung { get; set; }
        public decimal SimpananModal { get; set; }
        public decimal SimpananUmum { get; set; }
        public decimal TotalSimpanan { get; set; }
    }

    private class SimpananReportRow
    {
        public string KodeTransaksi { get; set; } = "";
        public DateTime TanggalTransaksi { get; set; }
        public string NoRekening { get; set; } = "";
        public string NamaAnggota { get; set; } = "";
        public string NamaProduk { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string JenisTransaksi { get; set; } = "";
        public decimal Nominal { get; set; }
        public decimal SaldoSesudah { get; set; }
        public string Keterangan { get; set; } = "";
    }

    private class PinjamanReportRow
    {
        public string NoPinjaman { get; set; } = "";
        public string NoAnggota { get; set; } = "";
        public string NamaAnggota { get; set; } = "";
        public string NamaProduk { get; set; } = "";
        public decimal JumlahPokok { get; set; }
        public int TenorBulan { get; set; }
        public decimal TotalAngsuranPerBulan { get; set; }
        public decimal SisaPokok { get; set; }
        public string JenisAgunan { get; set; } = "";
        public string Status { get; set; } = "";
        public int Kolektibilitas { get; set; }
        public DateTime TanggalPengajuan { get; set; }
    }
}