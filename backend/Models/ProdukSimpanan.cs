namespace KoperasiAPI.Models;

public class ProdukSimpanan
{
    public int Id { get; set; }
    public string Kode { get; set; } = string.Empty;      // Contoh: SP, SW, SU, SPN
    public string Nama { get; set; } = string.Empty;      // Contoh: Simpanan Pokok, Simpanan Sukarela
    public string Kategori { get; set; } = "Umum";        // "Anggota" (Ekuitas/Modal) atau "Umum" (Tabungan)
    public decimal NominalWajib { get; set; } = 0;        // Diisi untuk kategori Anggota (misal Pokok/Wajib)
    public decimal BungaPersen { get; set; } = 0;         // Bunga per tahun (%) untuk kategori Umum
    public decimal BiayaAdmin { get; set; } = 0;
    public decimal SaldoMinimum { get; set; } = 0;
    public bool BisaDitarik { get; set; } = true;         // false untuk Simpanan Pokok/Wajib
    public string Deskripsi { get; set; } = string.Empty;
    public bool Aktif { get; set; } = true;

    public ICollection<RekeningSimpanan> DaftarRekening { get; set; } = new List<RekeningSimpanan>();
}