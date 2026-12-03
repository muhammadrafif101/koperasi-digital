namespace KoperasiAPI.Models;

public class Pinjaman
{
    public int Id { get; set; }
    public string NoPinjaman { get; set; } = string.Empty; // Contoh: PNJ-2026-0001
    public int AnggotaId { get; set; }
    public int ProdukPinjamanId { get; set; }
    public decimal JumlahPokok { get; set; }
    public decimal BungaPersen { get; set; }
    public int TenorBulan { get; set; }
    public decimal AngsuranPokokPerBulan { get; set; }
    public decimal AngsuranBungaPerBulan { get; set; }
    public decimal TotalAngsuranPerBulan { get; set; }
    public decimal SisaPokok { get; set; }
    public string TujuanPinjaman { get; set; } = string.Empty;

    // Informasi Agunan / Jaminan
    public string JenisAgunan { get; set; } = "Tanpa Agunan"; // Contoh: "BPKB Motor", "SHM", "Tanpa Agunan"
    public string? KeteranganAgunan { get; set; }
    public decimal NilaiTaksiranAgunan { get; set; } = 0;

    // Status & Kolektibilitas (1=Lancar, 2=DPK, 3=Kurang Lancar, 4=Diragukan, 5=Macet)
    public string Status { get; set; } = "Menunggu"; // "Menunggu", "Aktif", "Ditolak", "Lunas"
    public int Kolektibilitas { get; set; } = 1;

    public DateTime TanggalPengajuan { get; set; } = DateTime.UtcNow;
    public DateTime? TanggalDisetujui { get; set; }
    public int? DisetujuiOlehPenggunaId { get; set; }
    public DateTime? TanggalJatuhTempoBerikutnya { get; set; }

    public Anggota Anggota { get; set; } = null!;
    public ProdukPinjaman ProdukPinjaman { get; set; } = null!;
    public Pengguna? DisetujuiOlehPengguna { get; set; }
    public ICollection<AngsuranPinjaman> DaftarAngsuran { get; set; } = new List<AngsuranPinjaman>();
}