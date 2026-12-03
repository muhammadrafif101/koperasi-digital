namespace KoperasiAPI.Models;

public class PembagianShu
{
    public int Id { get; set; }
    public int TahunBuku { get; set; }                      // Contoh: 2026
    public int AnggotaId { get; set; }
    public decimal TotalSimpananModal { get; set; }         // Total Simpanan Pokok + Wajib anggota
    public decimal IndeksSahamPersen { get; set; }          // Porsi (%) modal anggota terhadap total modal koperasi
    public decimal ShuJasaModal { get; set; }
    public decimal ShuJasaUsaha { get; set; }
    public decimal TotalShuDiterima { get; set; }
    public string Status { get; set; } = "Dihitung";        // "Dihitung", "Dibagikan"
    public DateTime TanggalHitung { get; set; } = DateTime.UtcNow;

    public Anggota Anggota { get; set; } = null!;
}