using System.ComponentModel.DataAnnotations;

namespace KoperasiAPI.DTOs;

public class UpdateProfilRequest
{
    [Required] public string NamaKoperasi { get; set; } = string.Empty;
    [Required] public string Tagline { get; set; } = string.Empty;
    [Required] public string TentangKami { get; set; } = string.Empty;
    [Required] public string Alamat { get; set; } = string.Empty;
    [Required] public string NoTelepon { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string JamOperasional { get; set; } = string.Empty;
}

public class UbahStatusAnggotaRequest
{
    [Required]
    public string Status { get; set; } = "Aktif"; // "Aktif" atau "Keluar"
}

public class BukaRekeningRequest
{
    [Required] public int AnggotaId { get; set; }
    [Required] public int ProdukSimpananId { get; set; }
    [Range(0, 10000000000)] public decimal SetoranAwal { get; set; } = 0;
}

public class TransaksiSimpananRequest
{
    [Required] public int RekeningSimpananId { get; set; }
    [Required] public string JenisTransaksi { get; set; } = "Setor"; // "Setor" atau "Tarik"
    [Range(1000, 10000000000, ErrorMessage = "Nominal minimal Rp 1.000.")]
    public decimal Nominal { get; set; }
    public string? Keterangan { get; set; }
}

public class GenerateBungaRequest
{
    public string? Keterangan { get; set; }
}