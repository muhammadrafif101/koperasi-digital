namespace KoperasiAPI.Models;

public class Pengguna
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Peran { get; set; } = "Anggota"; // "Admin", "Staf", "Anggota"
    public bool Aktif { get; set; } = true;
    public DateTime DibuatPada { get; set; } = DateTime.UtcNow;

    // Relasi opsional 1-to-1 ke profil Anggota
    public Anggota? Anggota { get; set; }
}