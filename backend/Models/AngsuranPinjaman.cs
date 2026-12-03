namespace KoperasiAPI.Models;

public class AngsuranPinjaman
{
    public int Id { get; set; }
    public string NoKwitansi { get; set; } = string.Empty; // Contoh: KWT-20261203-0001
    public int PinjamanId { get; set; }
    public int AngsuranKe { get; set; }
    public decimal BayarPokok { get; set; }
    public decimal BayarBunga { get; set; }
    public decimal BayarDenda { get; set; } = 0;
    public decimal TotalBayar { get; set; }
    public decimal SisaPokokSesudah { get; set; }
    public DateTime TanggalBayar { get; set; } = DateTime.UtcNow;
    public int? DiterimaOlehPenggunaId { get; set; }
    public string? Keterangan { get; set; }

    public Pinjaman Pinjaman { get; set; } = null!;
    public Pengguna? DiterimaOlehPengguna { get; set; }
}