using System.ComponentModel.DataAnnotations;

namespace KoperasiAPI.DTOs;

public class AjukanPinjamanRequest
{
    [Required] public int ProdukPinjamanId { get; set; }

    [Range(500000, 1000000000, ErrorMessage = "Jumlah pokok minimal Rp 500.000.")]
    public decimal JumlahPokok { get; set; }

    [Range(1, 60, ErrorMessage = "Tenor antara 1 - 60 bulan.")]
    public int TenorBulan { get; set; }

    [Required(ErrorMessage = "Tujuan pinjaman wajib diisi.")]
    [MaxLength(300)]
    public string TujuanPinjaman { get; set; } = string.Empty;

    public string JenisAgunan { get; set; } = "Tanpa Agunan"; // Misal: "BPKB Motor", "SHM", "Tanpa Agunan"
    public string? KeteranganAgunan { get; set; }
    [Range(0, 100000000000)] public decimal NilaiTaksiranAgunan { get; set; } = 0;
}

public class BayarAngsuranRequest
{
    [Range(0, 10000000000)] public decimal BayarPokok { get; set; }
    [Range(0, 10000000000)] public decimal BayarBunga { get; set; }
    [Range(0, 10000000000)] public decimal BayarDenda { get; set; } = 0;
    public string? Keterangan { get; set; }
}

public class UpdateKolektibilitasRequest
{
    [Range(1, 5, ErrorMessage = "Kolektibilitas harus antara 1 (Lancar) sampai 5 (Macet).")]
    public int Kolektibilitas { get; set; }
}

public class HitungShuRequest
{
    [Range(2020, 2100)] public int TahunBuku { get; set; } = 2026;
    [Range(0, 100000000000)] public decimal TotalShuJasaModal { get; set; }
    [Range(0, 100000000000)] public decimal TotalShuJasaUsaha { get; set; }
}