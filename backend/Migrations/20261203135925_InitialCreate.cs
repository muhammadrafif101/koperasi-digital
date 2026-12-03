using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KoperasiAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pengguna",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Peran = table.Column<string>(type: "text", nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false),
                    DibuatPada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pengguna", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "produk_pinjaman",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    BungaPersen = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    TipeBunga = table.Column<string>(type: "text", nullable: false),
                    PlafonMin = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PlafonMax = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TenorMaxBulan = table.Column<int>(type: "integer", nullable: false),
                    DendaPersen = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produk_pinjaman", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "produk_simpanan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Kategori = table.Column<string>(type: "text", nullable: false),
                    NominalWajib = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BungaPersen = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    BiayaAdmin = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoMinimum = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BisaDitarik = table.Column<bool>(type: "boolean", nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produk_simpanan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "profil_koperasi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NamaKoperasi = table.Column<string>(type: "text", nullable: false),
                    Tagline = table.Column<string>(type: "text", nullable: false),
                    TentangKami = table.Column<string>(type: "text", nullable: false),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    NoTelepon = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    JamOperasional = table.Column<string>(type: "text", nullable: false),
                    DiperbaruiPada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_profil_koperasi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "anggota",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PenggunaId = table.Column<int>(type: "integer", nullable: true),
                    NoAnggota = table.Column<string>(type: "text", nullable: false),
                    Nik = table.Column<string>(type: "text", nullable: false),
                    NamaLengkap = table.Column<string>(type: "text", nullable: false),
                    NoTelepon = table.Column<string>(type: "text", nullable: false),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    TanggalGabung = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anggota", x => x.Id);
                    table.ForeignKey(
                        name: "FK_anggota_pengguna_PenggunaId",
                        column: x => x.PenggunaId,
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "pembagian_shu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TahunBuku = table.Column<int>(type: "integer", nullable: false),
                    AnggotaId = table.Column<int>(type: "integer", nullable: false),
                    TotalSimpananModal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    IndeksSahamPersen = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    ShuJasaModal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ShuJasaUsaha = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalShuDiterima = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    TanggalHitung = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pembagian_shu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pembagian_shu_anggota_AnggotaId",
                        column: x => x.AnggotaId,
                        principalTable: "anggota",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pinjaman",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NoPinjaman = table.Column<string>(type: "text", nullable: false),
                    AnggotaId = table.Column<int>(type: "integer", nullable: false),
                    ProdukPinjamanId = table.Column<int>(type: "integer", nullable: false),
                    JumlahPokok = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BungaPersen = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    TenorBulan = table.Column<int>(type: "integer", nullable: false),
                    AngsuranPokokPerBulan = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    AngsuranBungaPerBulan = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAngsuranPerBulan = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SisaPokok = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TujuanPinjaman = table.Column<string>(type: "text", nullable: false),
                    JenisAgunan = table.Column<string>(type: "text", nullable: false),
                    KeteranganAgunan = table.Column<string>(type: "text", nullable: true),
                    NilaiTaksiranAgunan = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Kolektibilitas = table.Column<int>(type: "integer", nullable: false),
                    TanggalPengajuan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TanggalDisetujui = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisetujuiOlehPenggunaId = table.Column<int>(type: "integer", nullable: true),
                    TanggalJatuhTempoBerikutnya = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pinjaman", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pinjaman_anggota_AnggotaId",
                        column: x => x.AnggotaId,
                        principalTable: "anggota",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pinjaman_pengguna_DisetujuiOlehPenggunaId",
                        column: x => x.DisetujuiOlehPenggunaId,
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_pinjaman_produk_pinjaman_ProdukPinjamanId",
                        column: x => x.ProdukPinjamanId,
                        principalTable: "produk_pinjaman",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "rekening_simpanan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NoRekening = table.Column<string>(type: "text", nullable: false),
                    AnggotaId = table.Column<int>(type: "integer", nullable: false),
                    ProdukSimpananId = table.Column<int>(type: "integer", nullable: false),
                    Saldo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    TanggalBuka = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rekening_simpanan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_rekening_simpanan_anggota_AnggotaId",
                        column: x => x.AnggotaId,
                        principalTable: "anggota",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rekening_simpanan_produk_simpanan_ProdukSimpananId",
                        column: x => x.ProdukSimpananId,
                        principalTable: "produk_simpanan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "angsuran_pinjaman",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NoKwitansi = table.Column<string>(type: "text", nullable: false),
                    PinjamanId = table.Column<int>(type: "integer", nullable: false),
                    AngsuranKe = table.Column<int>(type: "integer", nullable: false),
                    BayarPokok = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BayarBunga = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BayarDenda = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalBayar = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SisaPokokSesudah = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TanggalBayar = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DiterimaOlehPenggunaId = table.Column<int>(type: "integer", nullable: true),
                    Keterangan = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_angsuran_pinjaman", x => x.Id);
                    table.ForeignKey(
                        name: "FK_angsuran_pinjaman_pengguna_DiterimaOlehPenggunaId",
                        column: x => x.DiterimaOlehPenggunaId,
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_angsuran_pinjaman_pinjaman_PinjamanId",
                        column: x => x.PinjamanId,
                        principalTable: "pinjaman",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transaksi_simpanan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KodeTransaksi = table.Column<string>(type: "text", nullable: false),
                    RekeningSimpananId = table.Column<int>(type: "integer", nullable: false),
                    JenisTransaksi = table.Column<string>(type: "text", nullable: false),
                    Nominal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoSebelum = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoSesudah = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Keterangan = table.Column<string>(type: "text", nullable: true),
                    DibuatOlehPenggunaId = table.Column<int>(type: "integer", nullable: true),
                    TanggalTransaksi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transaksi_simpanan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transaksi_simpanan_pengguna_DibuatOlehPenggunaId",
                        column: x => x.DibuatOlehPenggunaId,
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_transaksi_simpanan_rekening_simpanan_RekeningSimpananId",
                        column: x => x.RekeningSimpananId,
                        principalTable: "rekening_simpanan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "produk_pinjaman",
                columns: new[] { "Id", "Aktif", "BungaPersen", "DendaPersen", "Deskripsi", "Kode", "Nama", "PlafonMax", "PlafonMin", "TenorMaxBulan", "TipeBunga" },
                values: new object[,]
                {
                    { 1, true, 1.00m, 0.50m, "Pembiayaan fleksibel untuk berbagai kebutuhan anggota dengan bunga flat 1% per bulan.", "PMG", "Pinjaman Multiguna", 50000000m, 1000000m, 24, "Flat" },
                    { 2, true, 0.85m, 0.50m, "Fasilitas modal kerja ringan khusus anggota pelaku UMKM dengan tenor hingga 36 bulan.", "PMU", "Pinjaman Modal Usaha", 100000000m, 2000000m, 36, "Menurun" },
                    { 3, true, 1.25m, 0.50m, "Pinjaman cepat tanpa agunan khusus anggota aktif dengan proses verifikasi singkat.", "PKL", "Pinjaman Kilat Anggota", 10000000m, 500000m, 12, "Flat" }
                });

            migrationBuilder.InsertData(
                table: "produk_simpanan",
                columns: new[] { "Id", "Aktif", "BiayaAdmin", "BisaDitarik", "BungaPersen", "Deskripsi", "Kategori", "Kode", "Nama", "NominalWajib", "SaldoMinimum" },
                values: new object[,]
                {
                    { 1, true, 0m, false, 0m, "Simpanan wajib satu kali saat mendaftar sebagai anggota resmi koperasi (modal kepemilikan).", "Anggota", "SP", "Simpanan Pokok", 50000m, 50000m },
                    { 2, true, 0m, false, 0m, "Simpanan rutin bulanan anggota yang diperhitungkan dalam Indeks Saham & pembagian SHU tahunan.", "Anggota", "SW", "Simpanan Wajib", 25000m, 25000m },
                    { 3, true, 0m, true, 2.40m, "Tabungan harian fleksibel dengan bunga 2,40% per tahun dan bebas biaya administrasi.", "Umum", "SU", "Simpanan Sukarela", 0m, 50000m },
                    { 4, true, 0m, true, 3.60m, "Simpanan berencana untuk persiapan biaya pendidikan dengan suku bunga 3,60% per tahun.", "Umum", "SPN", "Simpanan Pendidikan", 0m, 25000m },
                    { 5, true, 0m, false, 3.60m, "Simpanan khusus menjelang Hari Raya dengan imbal hasil 3,60% per tahun.", "Umum", "SHR", "Simpanan Hari Raya", 0m, 25000m }
                });

            migrationBuilder.InsertData(
                table: "profil_koperasi",
                columns: new[] { "Id", "Alamat", "DiperbaruiPada", "Email", "JamOperasional", "NamaKoperasi", "NoTelepon", "Tagline", "TentangKami" },
                values: new object[] { 1, "Jl. Merdeka Raya No. 88, Bekasi, Jawa Barat", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "halo@kspsejahteradigital.id", "Senin - Jumat, 08.00 - 16.00 WIB", "KSP Sejahtera Digital", "(021) 8890-1234", "Solusi Simpan Pinjam Modern, Transparan, dan Berbasis Anggota", "Koperasi Simpan Pinjam yang berkomitmen memberdayakan ekonomi anggota melalui layanan tabungan berbunga kompetitif, pembiayaan adil, dan pembagian SHU yang transparan." });

            migrationBuilder.CreateIndex(
                name: "IX_anggota_Nik",
                table: "anggota",
                column: "Nik",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anggota_NoAnggota",
                table: "anggota",
                column: "NoAnggota",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_anggota_PenggunaId",
                table: "anggota",
                column: "PenggunaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_angsuran_pinjaman_DiterimaOlehPenggunaId",
                table: "angsuran_pinjaman",
                column: "DiterimaOlehPenggunaId");

            migrationBuilder.CreateIndex(
                name: "IX_angsuran_pinjaman_NoKwitansi",
                table: "angsuran_pinjaman",
                column: "NoKwitansi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_angsuran_pinjaman_PinjamanId",
                table: "angsuran_pinjaman",
                column: "PinjamanId");

            migrationBuilder.CreateIndex(
                name: "IX_pembagian_shu_AnggotaId",
                table: "pembagian_shu",
                column: "AnggotaId");

            migrationBuilder.CreateIndex(
                name: "IX_pembagian_shu_TahunBuku_AnggotaId",
                table: "pembagian_shu",
                columns: new[] { "TahunBuku", "AnggotaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pengguna_Email",
                table: "pengguna",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pinjaman_AnggotaId",
                table: "pinjaman",
                column: "AnggotaId");

            migrationBuilder.CreateIndex(
                name: "IX_pinjaman_DisetujuiOlehPenggunaId",
                table: "pinjaman",
                column: "DisetujuiOlehPenggunaId");

            migrationBuilder.CreateIndex(
                name: "IX_pinjaman_NoPinjaman",
                table: "pinjaman",
                column: "NoPinjaman",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pinjaman_ProdukPinjamanId",
                table: "pinjaman",
                column: "ProdukPinjamanId");

            migrationBuilder.CreateIndex(
                name: "IX_produk_pinjaman_Kode",
                table: "produk_pinjaman",
                column: "Kode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_produk_simpanan_Kode",
                table: "produk_simpanan",
                column: "Kode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rekening_simpanan_AnggotaId",
                table: "rekening_simpanan",
                column: "AnggotaId");

            migrationBuilder.CreateIndex(
                name: "IX_rekening_simpanan_NoRekening",
                table: "rekening_simpanan",
                column: "NoRekening",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rekening_simpanan_ProdukSimpananId",
                table: "rekening_simpanan",
                column: "ProdukSimpananId");

            migrationBuilder.CreateIndex(
                name: "IX_transaksi_simpanan_DibuatOlehPenggunaId",
                table: "transaksi_simpanan",
                column: "DibuatOlehPenggunaId");

            migrationBuilder.CreateIndex(
                name: "IX_transaksi_simpanan_KodeTransaksi",
                table: "transaksi_simpanan",
                column: "KodeTransaksi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_transaksi_simpanan_RekeningSimpananId",
                table: "transaksi_simpanan",
                column: "RekeningSimpananId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "angsuran_pinjaman");

            migrationBuilder.DropTable(
                name: "pembagian_shu");

            migrationBuilder.DropTable(
                name: "profil_koperasi");

            migrationBuilder.DropTable(
                name: "transaksi_simpanan");

            migrationBuilder.DropTable(
                name: "pinjaman");

            migrationBuilder.DropTable(
                name: "rekening_simpanan");

            migrationBuilder.DropTable(
                name: "produk_pinjaman");

            migrationBuilder.DropTable(
                name: "anggota");

            migrationBuilder.DropTable(
                name: "produk_simpanan");

            migrationBuilder.DropTable(
                name: "pengguna");
        }
    }
}
