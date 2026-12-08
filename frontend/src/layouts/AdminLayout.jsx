import { useEffect, useState } from 'react';
import { Outlet } from 'react-router-dom';
import api from '../services/api';
import AdminNavbar from './AdminNavbar';
import AdminSidebar from './AdminSidebar';
import AdminFooter from './AdminFooter';

export default function AdminLayout() {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const [notif, setNotif] = useState({ tipe: '', teks: '' });
  const [badges, setBadges] = useState({});

  const showNotif = (tipe, teks) => {
    setNotif({ tipe, teks });
    setTimeout(() => setNotif({ tipe: '', teks: '' }), 6000);
  };

  const refreshBadges = async () => {
    try {
      const res = await api.get('/admin/dashboard');
      setBadges(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    refreshBadges();
  }, []);

  return (
    <div className="min-h-screen bg-slate-100 flex text-slate-800">
      {/* Sidebar */}
      <AdminSidebar isOpen={sidebarOpen} badges={badges} />

      {/* Kolom Kanan: Navbar + Content (<Outlet />) + Footer */}
      <div className="flex-1 flex flex-col min-w-0">
        <AdminNavbar onToggleSidebar={() => setSidebarOpen((prev) => !prev)} />

        <main className="flex-1 p-5 lg:p-7 space-y-5">
          {notif.teks && (
            <div className={`p-4 rounded-2xl text-sm border ${
              notif.tipe === 'sukses'
                ? 'bg-emerald-50 border-emerald-200 text-emerald-800'
                : 'bg-red-50 border-red-200 text-red-700'
            }`}>
              {notif.teks}
            </div>
          )}

          {/* Ini padanan @yield('content') di Laravel! */}
          <Outlet context={{ showNotif, refreshBadges, stats: badges }} />
        </main>

        <AdminFooter />
      </div>
    </div>
  );
}