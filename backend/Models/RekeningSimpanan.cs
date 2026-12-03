namespace KoperasiAPI.Models;

public class RekeningSimpanan
{
    public int Id { get; set; }
    public string NoRekening { get; set; } = string.Empty; // Contoh: 101-2026-0001
    public int AnggotaId { get; set; }
    public int ProdukSimpananId { get; set; }
    public decimal Saldo { get; set; } = 0;
    public string Status { get; set; } = "Aktif";          // "Aktif", "Tutup"
    public DateTime TanggalBuka { get; set; } = DateTime.UtcNow;

    public Anggota Anggota { get; set; } = null!;
    public ProdukSimpanan ProdukSimpanan { get; set; } = null!;
    public ICollection<TransaksiSimpanan> DaftarTransaksi { get; set; } = new List<TransaksiSimpanan>();
}