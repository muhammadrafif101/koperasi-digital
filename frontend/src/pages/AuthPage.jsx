import { useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { Building2, ArrowLeft } from 'lucide-react';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function AuthPage() {
  const [searchParams] = useSearchParams();
  const [mode, setMode] = useState(searchParams.get('tab') === 'register' ? 'register' : 'login');
  const navigate = useNavigate();
  const { login } = useAuth();

  const [loginForm, setLoginForm] = useState({ email: '', password: '' });
  const [regForm, setRegForm] = useState({
    namaLengkap: '', nik: '', email: '', password: '', noTelepon: '', alamat: '',
  });
  const [pesan, setPesan] = useState({ tipe: '', teks: '' });
  const [loading, setLoading] = useState(false);

  const handleLogin = async (e) => {
    e.preventDefault();
    setPesan({ tipe: '', teks: '' });
    setLoading(true);
    try {
      const pengguna = await login(loginForm.email, loginForm.password);
      navigate(pengguna.peran === 'Anggota' ? '/portal' : '/admin');
    } catch (err) {
      setPesan({ tipe: 'error', teks: err.response?.data?.pesan || 'Gagal masuk. Cek email & password.' });
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async (e) => {
    e.preventDefault();
    setPesan({ tipe: '', teks: '' });
    setLoading(true);
    try {
      const res = await api.post('/auth/register', regForm);
      setPesan({
        tipe: 'sukses',
        teks: `${res.data.pesan} Nomor Anggota Anda: ${res.data.noAnggota}. Silakan masuk untuk memantau status.`,
      });
      setMode('login');
      setLoginForm({ email: regForm.email, password: '' });
    } catch (err) {
      const errors = err.response?.data?.errors;
      const detail = errors ? Object.values(errors).flat().join(' ') : err.response?.data?.pesan;
      setPesan({ tipe: 'error', teks: detail || 'Pendaftaran gagal.' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-slate-100 flex flex-col items-center justify-center p-4">
      <Link to="/" className="mb-6 flex items-center gap-2 text-sm text-slate-600 hover:text-emerald-700">
        <ArrowLeft className="w-4 h-4" /> Kembali ke Halaman Publik
      </Link>

      <div className="w-full max-w-md bg-white rounded-2xl shadow-lg border border-slate-200 p-8">
        <div className="flex items-center justify-center gap-2 text-emerald-800 font-bold text-xl mb-6">
          <Building2 className="w-6 h-6 text-emerald-600" />
          <span>Koperasi Digital</span>
        </div>

        <div className="grid grid-cols-2 bg-slate-100 p-1 rounded-xl mb-6">
          <button
            onClick={() => { setMode('login'); setPesan({ tipe: '', teks: '' }); }}
            className={`py-2 rounded-lg text-sm font-semibold cursor-pointer ${mode === 'login' ? 'bg-white text-emerald-800 shadow-sm' : 'text-slate-500'}`}
          >
            Masuk
          </button>
          <button
            onClick={() => { setMode('register'); setPesan({ tipe: '', teks: '' }); }}
            className={`py-2 rounded-lg text-sm font-semibold cursor-pointer ${mode === 'register' ? 'bg-white text-emerald-800 shadow-sm' : 'text-slate-500'}`}
          >
            Daftar Anggota
          </button>
        </div>

        {pesan.teks && (
          <div className={`mb-4 p-3 rounded-xl text-xs border ${
            pesan.tipe === 'sukses'
              ? 'bg-emerald-50 border-emerald-200 text-emerald-800'
              : 'bg-red-50 border-red-200 text-red-700'
          }`}>
            {pesan.teks}
          </div>
        )}

        {mode === 'login' ? (
          <form onSubmit={handleLogin} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Email</label>
              <input
                type="email"
                value={loginForm.email}
                onChange={(e) => setLoginForm({ ...loginForm, email: e.target.value })}
                placeholder="admin@koperasi.id atau email anggota"
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Password</label>
              <input
                type="password"
                value={loginForm.password}
                onChange={(e) => setLoginForm({ ...loginForm, password: e.target.value })}
                placeholder="••••••••"
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                required
              />
            </div>
            <button
              type="submit"
              disabled={loading}
              className="w-full py-3 rounded-xl bg-emerald-700 text-white font-semibold hover:bg-emerald-800 transition cursor-pointer disabled:opacity-50"
            >
              {loading ? 'Memproses...' : 'Masuk ke Sistem'}
            </button>
            <div className="text-[11px] text-slate-400 text-center pt-2">
              Demo Admin: <code>admin@koperasi.id</code> / <code>admin123</code>
            </div>
          </form>
        ) : (
          <form onSubmit={handleRegister} className="space-y-3">
            <input type="text" placeholder="Nama Lengkap" value={regForm.namaLengkap} onChange={(e) => setRegForm({ ...regForm, namaLengkap: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <input type="text" placeholder="NIK (16 digit)" maxLength={16} value={regForm.nik} onChange={(e) => setRegForm({ ...regForm, nik: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <input type="email" placeholder="Email" value={regForm.email} onChange={(e) => setRegForm({ ...regForm, email: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <input type="password" placeholder="Password (min. 6 karakter)" value={regForm.password} onChange={(e) => setRegForm({ ...regForm, password: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <input type="text" placeholder="No. Telepon / WhatsApp" value={regForm.noTelepon} onChange={(e) => setRegForm({ ...regForm, noTelepon: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <textarea placeholder="Alamat Lengkap" rows={2} value={regForm.alamat} onChange={(e) => setRegForm({ ...regForm, alamat: e.target.value })} className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm" required />
            <button
              type="submit"
              disabled={loading}
              className="w-full py-3 rounded-xl bg-emerald-700 text-white font-semibold hover:bg-emerald-800 transition cursor-pointer disabled:opacity-50"
            >
              {loading ? 'Mendaftarkan...' : 'Daftar Jadi Calon Anggota'}
            </button>
          </form>
        )}
      </div>
    </div>
  );
}