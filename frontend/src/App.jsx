import { BrowserRouter, Routes, Route, Navigate, useOutletContext } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import PublikPage from './pages/PublikPage';
import AuthPage from './pages/AuthPage';
import PortalAnggotaPage from './pages/PortalAnggotaPage';
import AdminLayout from './layouts/AdminLayout';
import { DashboardPage, AnggotaPage, SimpananPage } from './pages/admin/AdminCorePages';
import { TabPinjaman, TabShu, TabLaporan, TabProfil } from './pages/admin/AdminPinjamanShuLaporan';

function ProtectedRoute({ allowedRoles, children }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/auth" replace />;
  if (!allowedRoles.includes(user.peran)) return <Navigate to="/" replace />;
  return children;
}

// Penghubung otomatis antara AdminLayout (<Outlet />) dan komponen tab yang sudah dibuat
function AdminOutletBridge({ Component }) {
  const { showNotif, refreshBadges } = useOutletContext();
  return <Component showNotif={showNotif} onDataChanged={refreshBadges} />;
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<PublikPage />} />
          <Route path="/auth" element={<AuthPage />} />

          <Route
            path="/portal"
            element={
              <ProtectedRoute allowedRoles={['Anggota']}>
                <PortalAnggotaPage />
              </ProtectedRoute>
            }
          />

          {/* Nested Routes Admin: Semua halaman di bawah ini otomatis memakai AdminLayout */}
          <Route
            path="/admin"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Staf']}>
                <AdminLayout />
              </ProtectedRoute>
            }
          >
            <Route index element={<DashboardPage />} />
            <Route path="anggota" element={<AnggotaPage />} />
            <Route path="simpanan" element={<SimpananPage />} />
            <Route path="pinjaman" element={<AdminOutletBridge Component={TabPinjaman} />} />
            <Route path="shu" element={<AdminOutletBridge Component={TabShu} />} />
            <Route path="laporan" element={<AdminOutletBridge Component={TabLaporan} />} />
            <Route path="profil" element={<AdminOutletBridge Component={TabProfil} />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}