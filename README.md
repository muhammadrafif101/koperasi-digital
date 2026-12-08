# Koperasi Digital — Fullstack Core Cooperative System

Aplikasi web sistem informasi **Koperasi Simpan Pinjam (KSP)** berbasis arsitektur terpisah (*Decoupled REST API + SPA*), dirancang dengan alur bisnis koperasi nyata: pemisahan **Simpanan Anggota (Ekuitas/Modal)** vs **Simpanan Umum (Tabungan Berbunga)**, pembiayaan dengan **Agunan & Kolektibilitas (1–5)**, perhitungan **Indeks Saham & SHU Tahunan**, serta pelaporan **PDF & Excel**.

## Tech Stack
- **Backend:** ASP.NET Core 8 Web API (C#), Entity Framework Core (Code-First), PostgreSQL, JWT Bearer Authentication, BCrypt, Swagger/OpenAPI
- **Reporting Engine:** QuestPDF (A4 Landscape PDF), ClosedXML (Excel `.xlsx`)
- **Frontend:** React (Vite), React Router (Nested Layouts), Tailwind CSS v4, Axios (JWT Interceptor), Lucide Icons

## Fitur Utama

### 1. Portal Publik (`/`)
- Company Profile dinamis (dikelola dari Admin Dashboard)
- Katalog produk Simpanan Anggota, Simpanan Umum, & Pinjaman real-time dari database
- **Kalkulator Simulasi Pinjaman** (mendukung metode bunga **Flat** & **Menurun**)
- Pendaftaran Calon Anggota baru

### 2. Portal Anggota (`/portal` — Role: `Anggota`)
- Ringkasan saldo terpisah: Modal/Saham (`SP + SW`), Simpanan Umum, & Sisa Pinjaman
- Daftar rekening & filter riwayat mutasi transaksi pribadi
- Pengajuan pinjaman baru lengkap dengan data Agunan
- Transparansi **Indeks Saham (%) & Riwayat Pembagian SHU Tahunan**

### 3. Admin Dashboard (`/admin` — Role: `Admin`, `Staf`)
- Layout modular (*config-driven treeview sidebar*, live menu search, real-time clock)
- Dashboard statistik dana kelolaan, anggota, & outstanding pinjaman
- Verifikasi & aktivasi calon anggota (otomatis membuka 3 rekening standar: `SP`, `SW`, `SU`)
- Transaksi Setor/Tarik (dengan validasi aturan *BisaDitarik* & *SaldoMinimum*) + **Otomasi Generate Bunga Bulanan**
- Approval/Penolakan pinjaman, pencatatan angsuran (pisah **Pokok, Bunga, Denda** + auto-Lunas), & update **Kolektibilitas 1–5**
- Perhitungan otomatis **Indeks Saham & SHU Tahunan** (Jasa Modal + Jasa Usaha)
- **Pusat Laporan:** Preview tabel berfilter + Export **PDF** & **Excel (`.xlsx`)**
- CMS pengaturan **Company Profile**

## Cara Menjalankan di Lokal

### 1. Backend (`ASP.NET Core 8 + PostgreSQL`)
Buat file `backend/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=koperasi_digital;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "KoperasiDigitalSuperSecretKey2026Minimal32Karakter!",
    "Issuer": "KoperasiAPI",
    "Audience": "KoperasiClient",
    "ExpireMinutes": 1440
  }
}
```
Jalankan migration & server:
```bash
cd backend
dotnet ef database update
dotnet run
```
Swagger UI tersedia di `http://localhost:5062/swagger`.  
*(Akun Admin default dibuat otomatis saat pertama kali jalan: `admin@koperasi.id` / `admin123`)*

### 2. Frontend (`React + Vite`)
```bash
cd frontend
npm install
npm run dev
```
Akses aplikasi di `http://localhost:5173`.
