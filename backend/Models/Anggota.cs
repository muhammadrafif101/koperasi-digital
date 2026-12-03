namespace KoperasiAPI.Models;

public class Anggota
{
    public int Id { get; set; }
    public int? PenggunaId { get; set; } // Nullable: anggota bisa didaftarkan admin sebelum punya akun portal
    public string NoAnggota { get; set; } = string.Empty; // Contoh: KOP-2026-0001
    public string Nik { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
    public string Alamat { get; set; } = string.Empty;
    public DateTime TanggalGabung { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Menunggu"; // "Menunggu", "Aktif", "Keluar"

    public Pengguna? Pengguna { get; set; }
    public ICollection<RekeningSimpanan> DaftarRekening { get; set; } = new List<RekeningSimpanan>();
    public ICollection<Pinjaman> DaftarPinjaman { get; set; } = new List<Pinjaman>();
    public ICollection<PembagianShu> DaftarShu { get; set; } = new List<PembagianShu>();
}