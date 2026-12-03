using KoperasiAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace KoperasiAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ProfilKoperasi> ProfilKoperasi => Set<ProfilKoperasi>();
    public DbSet<Pengguna> Pengguna => Set<Pengguna>();
    public DbSet<Anggota> Anggota => Set<Anggota>();
    public DbSet<ProdukSimpanan> ProdukSimpanan => Set<ProdukSimpanan>();
    public DbSet<RekeningSimpanan> RekeningSimpanan => Set<RekeningSimpanan>();
    public DbSet<TransaksiSimpanan> TransaksiSimpanan => Set<TransaksiSimpanan>();
    public DbSet<ProdukPinjaman> ProdukPinjaman => Set<ProdukPinjaman>();
    public DbSet<Pinjaman> Pinjaman => Set<Pinjaman>();
    public DbSet<AngsuranPinjaman> AngsuranPinjaman => Set<AngsuranPinjaman>();
    public DbSet<PembagianShu> PembagianShu => Set<PembagianShu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Mapping nama tabel PostgreSQL (snake_case Bahasa Indonesia)
        modelBuilder.Entity<ProfilKoperasi>().ToTable("profil_koperasi");
        modelBuilder.Entity<Pengguna>().ToTable("pengguna");
        modelBuilder.Entity<Anggota>().ToTable("anggota");
        modelBuilder.Entity<ProdukSimpanan>().ToTable("produk_simpanan");
        modelBuilder.Entity<RekeningSimpanan>().ToTable("rekening_simpanan");
        modelBuilder.Entity<TransaksiSimpanan>().ToTable("transaksi_simpanan");
        modelBuilder.Entity<ProdukPinjaman>().ToTable("produk_pinjaman");
        modelBuilder.Entity<Pinjaman>().ToTable("pinjaman");
        modelBuilder.Entity<AngsuranPinjaman>().ToTable("angsuran_pinjaman");
        modelBuilder.Entity<PembagianShu>().ToTable("pembagian_shu");

        // 2. Unique Index
        modelBuilder.Entity<Pengguna>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<Anggota>().HasIndex(a => a.NoAnggota).IsUnique();
        modelBuilder.Entity<Anggota>().HasIndex(a => a.Nik).IsUnique();
        modelBuilder.Entity<Anggota>().HasIndex(a => a.PenggunaId).IsUnique();
        modelBuilder.Entity<ProdukSimpanan>().HasIndex(p => p.Kode).IsUnique();
        modelBuilder.Entity<RekeningSimpanan>().HasIndex(r => r.NoRekening).IsUnique();
        modelBuilder.Entity<TransaksiSimpanan>().HasIndex(t => t.KodeTransaksi).IsUnique();
        modelBuilder.Entity<ProdukPinjaman>().HasIndex(p => p.Kode).IsUnique();
        modelBuilder.Entity<Pinjaman>().HasIndex(p => p.NoPinjaman).IsUnique();
        modelBuilder.Entity<AngsuranPinjaman>().HasIndex(a => a.NoKwitansi).IsUnique();
        modelBuilder.Entity<PembagianShu>().HasIndex(s => new { s.TahunBuku, s.AnggotaId }).IsUnique();

        // 3. Relasi & aturan hapus (Restrict untuk keamanan data keuangan)
        modelBuilder.Entity<Anggota>()
            .HasOne(a => a.Pengguna)
            .WithOne(p => p.Anggota)
            .HasForeignKey<Anggota>(a => a.PenggunaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<RekeningSimpanan>()
            .HasOne(r => r.Anggota)
            .WithMany(a => a.DaftarRekening)
            .HasForeignKey(r => r.AnggotaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RekeningSimpanan>()
            .HasOne(r => r.ProdukSimpanan)
            .WithMany(p => p.DaftarRekening)
            .HasForeignKey(r => r.ProdukSimpananId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TransaksiSimpanan>()
            .HasOne(t => t.RekeningSimpanan)
            .WithMany(r => r.DaftarTransaksi)
            .HasForeignKey(t => t.RekeningSimpananId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TransaksiSimpanan>()
            .HasOne(t => t.DibuatOlehPengguna)
            .WithMany()
            .HasForeignKey(t => t.DibuatOlehPenggunaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Pinjaman>()
            .HasOne(p => p.Anggota)
            .WithMany(a => a.DaftarPinjaman)
            .HasForeignKey(p => p.AnggotaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pinjaman>()
            .HasOne(p => p.ProdukPinjaman)
            .WithMany(pr => pr.DaftarPinjaman)
            .HasForeignKey(p => p.ProdukPinjamanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pinjaman>()
            .HasOne(p => p.DisetujuiOlehPengguna)
            .WithMany()
            .HasForeignKey(p => p.DisetujuiOlehPenggunaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AngsuranPinjaman>()
            .HasOne(a => a.Pinjaman)
            .WithMany(p => p.DaftarAngsuran)
            .HasForeignKey(a => a.PinjamanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AngsuranPinjaman>()
            .HasOne(a => a.DiterimaOlehPengguna)
            .WithMany()
            .HasForeignKey(a => a.DiterimaOlehPenggunaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PembagianShu>()
            .HasOne(s => s.Anggota)
            .WithMany(a => a.DaftarShu)
            .HasForeignKey(s => s.AnggotaId)
            .OnDelete(DeleteBehavior.Restrict);

        // 4. Presisi angka uang (18,2) dan persentase
        modelBuilder.Entity<ProdukSimpanan>().Property(p => p.NominalWajib).HasPrecision(18, 2);
        modelBuilder.Entity<ProdukSimpanan>().Property(p => p.BungaPersen).HasPrecision(5, 2);
        modelBuilder.Entity<ProdukSimpanan>().Property(p => p.BiayaAdmin).HasPrecision(18, 2);
        modelBuilder.Entity<ProdukSimpanan>().Property(p => p.SaldoMinimum).HasPrecision(18, 2);

        modelBuilder.Entity<RekeningSimpanan>().Property(r => r.Saldo).HasPrecision(18, 2);

        modelBuilder.Entity<TransaksiSimpanan>().Property(t => t.Nominal).HasPrecision(18, 2);
        modelBuilder.Entity<TransaksiSimpanan>().Property(t => t.SaldoSebelum).HasPrecision(18, 2);
        modelBuilder.Entity<TransaksiSimpanan>().Property(t => t.SaldoSesudah).HasPrecision(18, 2);

        modelBuilder.Entity<ProdukPinjaman>().Property(p => p.BungaPersen).HasPrecision(5, 2);
        modelBuilder.Entity<ProdukPinjaman>().Property(p => p.PlafonMin).HasPrecision(18, 2);
        modelBuilder.Entity<ProdukPinjaman>().Property(p => p.PlafonMax).HasPrecision(18, 2);
        modelBuilder.Entity<ProdukPinjaman>().Property(p => p.DendaPersen).HasPrecision(5, 2);

        modelBuilder.Entity<Pinjaman>().Property(p => p.JumlahPokok).HasPrecision(18, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.BungaPersen).HasPrecision(5, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.AngsuranPokokPerBulan).HasPrecision(18, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.AngsuranBungaPerBulan).HasPrecision(18, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.TotalAngsuranPerBulan).HasPrecision(18, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.SisaPokok).HasPrecision(18, 2);
        modelBuilder.Entity<Pinjaman>().Property(p => p.NilaiTaksiranAgunan).HasPrecision(18, 2);

        modelBuilder.Entity<AngsuranPinjaman>().Property(a => a.BayarPokok).HasPrecision(18, 2);
        modelBuilder.Entity<AngsuranPinjaman>().Property(a => a.BayarBunga).HasPrecision(18, 2);
        modelBuilder.Entity<AngsuranPinjaman>().Property(a => a.BayarDenda).HasPrecision(18, 2);
        modelBuilder.Entity<AngsuranPinjaman>().Property(a => a.TotalBayar).HasPrecision(18, 2);
        modelBuilder.Entity<AngsuranPinjaman>().Property(a => a.SisaPokokSesudah).HasPrecision(18, 2);

        modelBuilder.Entity<PembagianShu>().Property(s => s.TotalSimpananModal).HasPrecision(18, 2);
        modelBuilder.Entity<PembagianShu>().Property(s => s.IndeksSahamPersen).HasPrecision(8, 4);
        modelBuilder.Entity<PembagianShu>().Property(s => s.ShuJasaModal).HasPrecision(18, 2);
        modelBuilder.Entity<PembagianShu>().Property(s => s.ShuJasaUsaha).HasPrecision(18, 2);
        modelBuilder.Entity<PembagianShu>().Property(s => s.TotalShuDiterima).HasPrecision(18, 2);

        // 5. Seed Data Awal (agar Halaman Publik langsung punya data begitu API jadi)
        modelBuilder.Entity<ProfilKoperasi>().HasData(
            new ProfilKoperasi
            {
                Id = 1,
                NamaKoperasi = "KSP Sejahtera Digital",
                Tagline = "Solusi Simpan Pinjam Modern, Transparan, dan Berbasis Anggota",
                TentangKami = "Koperasi Simpan Pinjam yang berkomitmen memberdayakan ekonomi anggota melalui layanan tabungan berbunga kompetitif, pembiayaan adil, dan pembagian SHU yang transparan.",
                Alamat = "Jl. Merdeka Raya No. 88, Bekasi, Jawa Barat",
                NoTelepon = "(021) 8890-1234",
                Email = "halo@kspsejahteradigital.id",
                JamOperasional = "Senin - Jumat, 08.00 - 16.00 WIB",
                DiperbaruiPada = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<ProdukSimpanan>().HasData(
            new ProdukSimpanan
            {
                Id = 1,
                Kode = "SP",
                Nama = "Simpanan Pokok",
                Kategori = "Anggota",
                NominalWajib = 50000,
                BungaPersen = 0,
                BiayaAdmin = 0,
                SaldoMinimum = 50000,
                BisaDitarik = false,
                Deskripsi = "Simpanan wajib satu kali saat mendaftar sebagai anggota resmi koperasi (modal kepemilikan).",
                Aktif = true
            },
            new ProdukSimpanan
            {
                Id = 2,
                Kode = "SW",
                Nama = "Simpanan Wajib",
                Kategori = "Anggota",
                NominalWajib = 25000,
                BungaPersen = 0,
                BiayaAdmin = 0,
                SaldoMinimum = 25000,
                BisaDitarik = false,
                Deskripsi = "Simpanan rutin bulanan anggota yang diperhitungkan dalam Indeks Saham & pembagian SHU tahunan.",
                Aktif = true
            },
            new ProdukSimpanan
            {
                Id = 3,
                Kode = "SU",
                Nama = "Simpanan Sukarela",
                Kategori = "Umum",
                NominalWajib = 0,
                BungaPersen = 2.40m,
                BiayaAdmin = 0,
                SaldoMinimum = 50000,
                BisaDitarik = true,
                Deskripsi = "Tabungan harian fleksibel dengan bunga 2,40% per tahun dan bebas biaya administrasi.",
                Aktif = true
            },
            new ProdukSimpanan
            {
                Id = 4,
                Kode = "SPN",
                Nama = "Simpanan Pendidikan",
                Kategori = "Umum",
                NominalWajib = 0,
                BungaPersen = 3.60m,
                BiayaAdmin = 0,
                SaldoMinimum = 25000,
                BisaDitarik = true,
                Deskripsi = "Simpanan berencana untuk persiapan biaya pendidikan dengan suku bunga 3,60% per tahun.",
                Aktif = true
            },
            new ProdukSimpanan
            {
                Id = 5,
                Kode = "SHR",
                Nama = "Simpanan Hari Raya",
                Kategori = "Umum",
                NominalWajib = 0,
                BungaPersen = 3.60m,
                BiayaAdmin = 0,
                SaldoMinimum = 25000,
                BisaDitarik = false,
                Deskripsi = "Simpanan khusus menjelang Hari Raya dengan imbal hasil 3,60% per tahun.",
                Aktif = true
            }
        );

        modelBuilder.Entity<ProdukPinjaman>().HasData(
            new ProdukPinjaman
            {
                Id = 1,
                Kode = "PMG",
                Nama = "Pinjaman Multiguna",
                BungaPersen = 1.00m,
                TipeBunga = "Flat",
                PlafonMin = 1000000,
                PlafonMax = 50000000,
                TenorMaxBulan = 24,
                DendaPersen = 0.50m,
                Deskripsi = "Pembiayaan fleksibel untuk berbagai kebutuhan anggota dengan bunga flat 1% per bulan.",
                Aktif = true
            },
            new ProdukPinjaman
            {
                Id = 2,
                Kode = "PMU",
                Nama = "Pinjaman Modal Usaha",
                BungaPersen = 0.85m,
                TipeBunga = "Menurun",
                PlafonMin = 2000000,
                PlafonMax = 100000000,
                TenorMaxBulan = 36,
                DendaPersen = 0.50m,
                Deskripsi = "Fasilitas modal kerja ringan khusus anggota pelaku UMKM dengan tenor hingga 36 bulan.",
                Aktif = true
            },
            new ProdukPinjaman
            {
                Id = 3,
                Kode = "PKL",
                Nama = "Pinjaman Kilat Anggota",
                BungaPersen = 1.25m,
                TipeBunga = "Flat",
                PlafonMin = 500000,
                PlafonMax = 10000000,
                TenorMaxBulan = 12,
                DendaPersen = 0.50m,
                Deskripsi = "Pinjaman cepat tanpa agunan khusus anggota aktif dengan proses verifikasi singkat.",
                Aktif = true
            }
        );
    }
}