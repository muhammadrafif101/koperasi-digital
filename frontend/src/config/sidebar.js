import {
  LayoutDashboard, Database, Users, Settings,
  Wallet, Award, Landmark, FileSpreadsheet
} from 'lucide-react';

export const adminSidebarConfig = [
  {
    code: 'dashboard',
    label: 'Dashboard',
    icon: LayoutDashboard,
    path: '/admin',
    end: true, // Cocok persis '/admin' saja
    roles: ['Admin', 'Staf'],
    children: [],
  },
  {
    code: 'menu_master',
    label: 'Master & Pengaturan',
    icon: Database,
    path: null,
    roles: ['Admin', 'Staf'],
    children: [
      {
        code: 'anggota',
        label: 'Master Anggota',
        icon: Users,
        path: '/admin/anggota',
        badgeKey: 'totalAnggotaMenunggu',
        roles: ['Admin', 'Staf'],
      },
      {
        code: 'company_profile',
        label: 'Company Profile',
        icon: Settings,
        path: '/admin/profil',
        roles: ['Admin'], // Khusus Admin (Staf otomatis disembunyikan!)
      },
    ],
  },
  {
    code: 'menu_simpanan',
    label: 'Simpanan & SHU',
    icon: Wallet,
    path: null,
    roles: ['Admin', 'Staf'],
    children: [
      {
        code: 'simpanan',
        label: 'Simpanan & Bunga',
        icon: Wallet,
        path: '/admin/simpanan',
        roles: ['Admin', 'Staf'],
      },
      {
        code: 'shu',
        label: 'Indeks Saham & SHU',
        icon: Award,
        path: '/admin/shu',
        roles: ['Admin', 'Staf'],
      },
    ],
  },
  {
    code: 'menu_pinjaman',
    label: 'Pinjaman & Angsuran',
    icon: Landmark,
    path: null,
    roles: ['Admin', 'Staf'],
    children: [
      {
        code: 'pinjaman',
        label: 'Pinjaman & Angsuran',
        icon: Landmark,
        path: '/admin/pinjaman',
        badgeKey: 'totalPengajuanMenunggu',
        roles: ['Admin', 'Staf'],
      },
    ],
  },
  {
    code: 'menu_laporan',
    label: 'Pelaporan',
    icon: FileSpreadsheet,
    path: null,
    roles: ['Admin', 'Staf'],
    children: [
      {
        code: 'laporan',
        label: 'Laporan PDF & Excel',
        icon: FileSpreadsheet,
        path: '/admin/laporan',
        roles: ['Admin', 'Staf'],
      },
    ],
  },
];