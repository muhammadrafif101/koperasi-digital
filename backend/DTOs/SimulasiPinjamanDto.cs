using System.ComponentModel.DataAnnotations;

namespace KoperasiAPI.DTOs;

public class SimulasiPinjamanRequest
{
    [Required]
    public int ProdukPinjamanId { get; set; }

    [Range(100000, 1000000000, ErrorMessage = "Jumlah pokok harus antara Rp 100.000 - Rp 1.000.000.000")]
    public decimal JumlahPokok { get; set; }

    [Range(1, 60, ErrorMessage = "Tenor harus antara 1 - 60 bulan")]
    public int TenorBulan { get; set; }
}