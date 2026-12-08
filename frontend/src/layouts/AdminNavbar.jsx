import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Menu, LogOut, Home, ChevronDown, User } from 'lucide-react';
import { useAuth } from '../context/AuthContext';

export default function AdminNavbar({ onToggleSidebar }) {
  const { user, logout } = useAuth();
  const [waktu, setWaktu] = useState('');
  const [menuUserOpen, setMenuUserOpen] = useState(false);

  // Jam real-time gaya navbar.blade.php lo!
  useEffect(() => {
    const updateJam = () => {
      const now = new Date();
      const jam = now.toLocaleTimeString('id-ID', { hour12: false });
      const tgl = new Intl.DateTimeFormat('id-ID', {
        weekday: 'long', day: '2-digit', month: 'long', year: 'numeric',
      }).format(now);
      setWaktu(`${jam} · ${tgl}`);
    };
    updateJam();
    const timer = setInterval(updateJam, 1000);
    return () => clearInterval(timer); // Bersihkan timer saat komponen dilepas
  }, []);

  return (
    <header className="h-14 bg-white border-b border-slate-200 px-4 flex items-center justify-between sticky top-0 z-20">
      <button
        onClick={onToggleSidebar}
        className="p-2 rounded-lg text-slate-600 hover:bg-slate-100 cursor-pointer"
        title="Buka / Tutup Sidebar"
      >
        <Menu className="w-5 h-5" />
      </button>

      <div className="flex items-center gap-4">
        <span className="hidden md:inline text-xs text-slate-500 font-medium">
          {waktu}
        </span>

        {/* Dropdown User */}
        <div className="relative">
          <button
            onClick={() => setMenuUserOpen((prev) => !prev)}
            className="flex items-center gap-2 px-3 py-1.5 rounded-xl hover:bg-slate-100 text-sm font-medium text-slate-700 cursor-pointer"
          >
            <div className="w-7 h-7 rounded-full bg-emerald-100 text-emerald-800 flex items-center justify-center">
              <User className="w-4 h-4" />
            </div>
            <span className="hidden sm:inline">{user?.namaLengkap || 'Admin'}</span>
            <ChevronDown className="w-4 h-4 text-slate-400" />
          </button>

          {menuUserOpen && (
            <div className="absolute right-0 mt-2 w-52 bg-white rounded-xl shadow-lg border border-slate-200 py-1.5 z-30">
              <div className="px-4 py-2 border-b border-slate-100">
                <div className="text-xs font-bold text-slate-800">{user?.namaLengkap}</div>
                <div className="text-[11px] text-slate-400">{user?.email} ({user?.peran})</div>
              </div>
              <Link
                to="/"
                onClick={() => setMenuUserOpen(false)}
                className="flex items-center gap-2 px-4 py-2 text-xs text-slate-700 hover:bg-slate-50"
              >
                <Home className="w-3.5 h-3.5 text-emerald-600" /> Lihat Halaman Publik
              </Link>
              <button
                onClick={logout}
                className="w-full flex items-center gap-2 px-4 py-2 text-xs text-red-600 hover:bg-red-50 cursor-pointer"
              >
                <LogOut className="w-3.5 h-3.5" /> Keluar (Logout)
              </button>
            </div>
          )}
        </div>
      </div>
    </header>
  );
}