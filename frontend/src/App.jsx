import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import PublikPage from './pages/PublikPage';
import AuthPage from './pages/AuthPage';
import PortalAnggotaPage from './pages/PortalAnggotaPage';

function ProtectedRoute({ allowedRoles, children }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/auth" replace />;
  if (!allowedRoles.includes(user.peran)) return <Navigate to="/" replace />;
  return children;
}

function PlaceholderPage({ judul }) {
  const { user, logout } = useAuth();
  return (
    <div className="min-h-screen flex flex-col items-center justify-center bg-slate-50 gap-4 p-6">
      <h1 className="text-2xl font-bold text-emerald-800">{judul}</h1>
      <p className="text-slate-600 text-sm">
        Login berhasil sebagai <strong>{user?.namaLengkap}</strong> ({user?.email} — Role: <strong>{user?.peran}</strong>)
      </p>
      <button onClick={logout} className="px-4 py-2 rounded-lg bg-red-600 text-white text-sm cursor-pointer">
        Keluar (Logout)
      </button>
    </div>
  );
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
          <Route
            path="/admin"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Staf']}>
                <PlaceholderPage judul="Admin Dashboard (Siap Dibangun di Tahap 6C!)" />
              </ProtectedRoute>
            }
          />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}