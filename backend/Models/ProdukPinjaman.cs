namespace KoperasiAPI.Models;

public class ProdukPinjaman
{
    public int Id { get; set; }
    public string Kode { get; set; } = string.Empty;          // Contoh: PMG, PMU
    public string Nama { get; set; } = string.Empty;
    public decimal BungaPersen { get; set; }                  // Bunga % per bulan
    public string TipeBunga { get; set; } = "Flat";           // "Flat" atau "Menurun"
    public decimal PlafonMin { get; set; }
    public decimal PlafonMax { get; set; }
    public int TenorMaxBulan { get; set; }
    public decimal DendaPersen { get; set; } = 0.50m;
    public string Deskripsi { get; set; } = string.Empty;
    public bool Aktif { get; set; } = true;

    public ICollection<Pinjaman> DaftarPinjaman { get; set; } = new List<Pinjaman>();
}