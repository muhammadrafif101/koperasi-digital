using System.ComponentModel.DataAnnotations;

namespace KoperasiAPI.DTOs;

public class RegisterAnggotaRequest
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
    [MaxLength(150)]
    public string NamaLengkap { get; set; } = string.Empty;

    [Required(ErrorMessage = "NIK wajib diisi.")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "NIK harus tepat 16 digit.")]
    public string Nik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [MinLength(6, ErrorMessage = "Password minimal 6 karakter.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nomor telepon wajib diisi.")]
    public string NoTelepon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alamat wajib diisi.")]
    public string Alamat { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}