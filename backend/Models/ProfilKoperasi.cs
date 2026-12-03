namespace KoperasiAPI.Models;

public class ProfilKoperasi
{
    public int Id { get; set; }
    public string NamaKoperasi { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string TentangKami { get; set; } = string.Empty;
    public string Alamat { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string JamOperasional { get; set; } = string.Empty;
    public DateTime DiperbaruiPada { get; set; } = DateTime.UtcNow;
}