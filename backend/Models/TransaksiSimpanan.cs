namespace KoperasiAPI.Models;

public class TransaksiSimpanan
{
    public int Id { get; set; }
    public string KodeTransaksi { get; set; } = string.Empty; // Contoh: TRX-20261203-0001
    public int RekeningSimpananId { get; set; }
    public string JenisTransaksi { get; set; } = "Setor";     // "Setor" (Kredit), "Tarik" (Debet), "Bunga"
    public decimal Nominal { get; set; }
    public decimal SaldoSebelum { get; set; }
    public decimal SaldoSesudah { get; set; }
    public string? Keterangan { get; set; }
    public int? DibuatOlehPenggunaId { get; set; }
    public DateTime TanggalTransaksi { get; set; } = DateTime.UtcNow;

    public RekeningSimpanan RekeningSimpanan { get; set; } = null!;
    public Pengguna? DibuatOlehPengguna { get; set; }
}