import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  Building2, LayoutDashboard, Users, Wallet, Landmark, Award,
  FileSpreadsheet, Settings, LogOut, Home, RefreshCw, CheckCircle2,
  Sparkles, Search
} from 'lucide-react';
import api, { formatRupiah, formatTanggal } from '../../services/api';
import { useAuth } from '../../context/AuthContext';
import { TabPinjaman, TabShu, TabLaporan, TabProfil } from './AdminPinjamanShuLaporan';

export default function AdminDashboardPage() {
  const { user, logout } = useAuth();
  const [menu, setMenu] = useState('dashboard');
  const [notif, setNotif] = useState({ tipe: '', teks: '' });

  // Data Dashboard, Anggota, & Simpanan
  const [stats, setStats] = useState(null);
  const [anggota, setAnggota] = useState([]);
  const [searchAnggota, setSearchAnggota] = useState('');
  const [statusAnggota, setStatusAnggota] = useState('');

  const [rekening, setRekening] = useState([]);
  const [transaksi, setTransaksi] = useState([]);
  const [formTrx, setFormTrx] = useState({
    rekeningSimpananId: '', jenisTransaksi: 'Setor', nominal: 100000, keterangan: '',
  });
  const [busy, setBusy] = useState(false);

  const showNotif = (tipe, teks) => {
    setNotif({ tipe, teks });
    setTimeout(() => setNotif({ tipe: '', teks: '' }), 6000);
  };

  const loadDashboard = async () => {
    const res = await api.get('/admin/dashboard');
    setStats(res.data);
  };

  const loadAnggota = async (q = searchAnggota, st = statusAnggota) => {
    const res = await api.get('/anggota', {
      params: { ...(q ? { search: q } : {}), ...(st ? { status: st } : {}) },
    });
    setAnggota(res.data);
  };

  const loadSimpanan = async () => {
    const [resRek, resTrx] = await Promise.all([
      api.get('/simpanan/rekening'),
      api.get('/simpanan/transaksi'),
    ]);
    setRekening(resRek.data);
    setTransaksi(resTrx.data);
    if (resRek.data.length > 0 && !formTrx.rekeningSimpananId) {
      setFormTrx((prev) => ({ ...prev, rekeningSimpananId: resRek.data[0].id }));
    }
  };

  useEffect(() => {
    loadDashboard();
    loadAnggota();
    loadSimpanan();
  }, []);

  const handleAktivasi = async (id) => {
    try {
      const res = await api.put(`/anggota/${id}/aktivasi`);
      showNotif('sukses', `${res.data.pesan} Rekening dibuka: ${res.data.rekeningOtomatisDibuat.join(', ')}`);
      loadAnggota();
      loadSimpanan();
      loadDashboard();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal aktivasi anggota.');
    }
  };

  const handleSubmitTransaksi = async (e) => {
    e.preventDefault();
    setBusy(true);
    try {
      const res = await api.post('/simpanan/transaksi', {
        rekeningSimpananId: Number(formTrx.rekeningSimpananId),
        jenisTransaksi: formTrx.jenisTransaksi,
        nominal: Number(formTrx.nominal),
        keterangan: formTrx.keterangan || null,
      });
      showNotif('sukses', `${res.data.pesan} Saldo baru ${res.data.noRekening}: ${formatRupiah(res.data.saldoSesudah)}`);
      setFormTrx((prev) => ({ ...prev, keterangan: '' }));
      loadSimpanan();
      loadDashboard();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Transaksi ditolak.');
    } finally {
      setBusy(false);
    }
  };

  const handleGenerateBunga = async () => {
    setBusy(true);
    try {
      const res = await api.post('/simpanan/generate-bunga', {
        keterangan: `Bunga Bulanan ${new Date().toLocaleDateString('id-ID', { month: 'long', year: 'numeric' })}`,
      });
      showNotif('sukses', `${res.data.pesan} (${res.data.jumlahRekeningDiproses} rekening, total ${formatRupiah(res.data.totalBungaDibagikan)})`);
      loadSimpanan();
      loadDashboard();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal generate bunga.');
    } finally {
      setBusy(false);
    }
  };

  const navItems = [
    { id: 'dashboard', label: 'Dashboard', icon: LayoutDashboard },
    { id: 'anggota', label: 'Anggota', icon: Users, badge: stats?.totalAnggotaMenunggu },
    { id: 'simpanan', label: 'Simpanan & Bunga', icon: Wallet },
    { id: 'pinjaman', label: 'Pinjaman & Angsuran', icon: Landmark, badge: stats?.totalPengajuanMenunggu },
    { id: 'shu', label: 'Indeks Saham & SHU', icon: Award },
    { id: 'laporan', label: 'Laporan PDF / Excel', icon: FileSpreadsheet },
    { id: 'profil', label: 'Company Profile', icon: Settings },
  ];

  return (
    <div className="min-h-screen bg-slate-100 flex flex-col lg:flex-row text-slate-800">
      {/* Sidebar */}
      <aside className="lg:w-64 bg-emerald-950 text-white flex flex-col shrink-0">
        <div className="p-5 border-b border-white/10 flex items-center gap-2.5">
          <Building2 className="w-6 h-6 text-amber-300" />
          <div>
            <div className="font-bold text-sm">Admin Koperasi</div>
            <div className="text-[11px] text-emerald-300">{user?.email}</div>
          </div>
        </div>

        <nav className="p-3 space-y-1 flex-1 overflow-x-auto flex lg:flex-col gap-1">
          {navItems.map((item) => {
            const Icon = item.icon;
            const active = menu === item.id;
            return (
              <button
                key={item.id}
                onClick={() => setMenu(item.id)}
                className={`flex items-center justify-between gap-2 px-3.5 py-2.5 rounded-xl text-xs font-semibold whitespace-nowrap transition cursor-pointer ${
                  active ? 'bg-emerald-700 text-white' : 'text-emerald-100/80 hover:bg-white/10'
                }`}
              >
                <span className="flex items-center gap-2.5">
                  <Icon className="w-4 h-4 shrink-0" />
                  {item.label}
                </span>
                {item.badge > 0 && (
                  <span className="px-2 py-0.5 rounded-full bg-amber-400 text-slate-950 text-[10px] font-bold">
                    {item.badge}
                  </span>
                )}
              </button>
            );
          })}
        </nav>

        <div className="p-3 border-t border-white/10 flex lg:flex-col gap-2">
          <Link to="/" className="flex items-center justify-center gap-2 px-3 py-2 rounded-xl bg-white/10 hover:bg-white/20 text-xs font-medium">
            <Home className="w-3.5 h-3.5" /> Lihat Halaman Publik
          </Link>
          <button onClick={logout} className="flex items-center justify-center gap-2 px-3 py-2 rounded-xl bg-red-600/80 hover:bg-red-600 text-xs font-medium cursor-pointer">
            <LogOut className="w-3.5 h-3.5" /> Keluar
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 p-5 lg:p-8 overflow-y-auto space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold text-slate-900 capitalize">
            {navItems.find((n) => n.id === menu)?.label}
          </h1>
          <button
            onClick={() => { loadDashboard(); loadAnggota(); loadSimpanan(); }}
            className="px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 inline-flex items-center gap-1.5 cursor-pointer"
          >
            <RefreshCw className="w-3.5 h-3.5" /> Refresh
          </button>
        </div>

        {notif.teks && (
          <div className={`p-4 rounded-2xl text-sm border ${
            notif.tipe === 'sukses' ? 'bg-emerald-50 border-emerald-200 text-emerald-800' : 'bg-red-50 border-red-200 text-red-700'
          }`}>
            {notif.teks}
          </div>
        )}

        {/* MENU 1: DASHBOARD RINGKASAN */}
        {menu === 'dashboard' && stats && (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
              <div className="text-xs text-slate-500">Anggota Aktif</div>
              <div className="text-3xl font-bold text-emerald-800 mt-1">{stats.totalAnggotaAktif}</div>
              <div className="text-xs text-amber-600 mt-2">{stats.totalAnggotaMenunggu} menunggu verifikasi</div>
            </div>
            <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
              <div className="text-xs text-slate-500">Total Dana Simpanan</div>
              <div className="text-2xl font-bold text-slate-900 mt-1">{formatRupiah(stats.totalDanaKelolaan)}</div>
              <div className="text-xs text-slate-500 mt-2">Modal: {formatRupiah(stats.totalSimpananAnggota)}</div>
            </div>
            <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
              <div className="text-xs text-slate-500">Simpanan Umum</div>
              <div className="text-2xl font-bold text-teal-800 mt-1">{formatRupiah(stats.totalSimpananUmum)}</div>
              <div className="text-xs text-slate-500 mt-2">Tabungan berbunga anggota</div>
            </div>
            <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
              <div className="text-xs text-slate-500">Outstanding Pinjaman ({stats.totalPinjamanAktif})</div>
              <div className="text-2xl font-bold text-blue-900 mt-1">{formatRupiah(stats.totalSisaPokokPinjaman)}</div>
              <div className="text-xs text-amber-600 mt-2">{stats.totalPengajuanMenunggu} pengajuan menunggu</div>
            </div>
          </div>
        )}

        {/* MENU 2: KELOLA ANGGOTA */}
        {menu === 'anggota' && (
          <div className="space-y-4">
            <div className="flex flex-wrap gap-3">
              <div className="relative flex-1 min-w-[220px]">
                <Search className="w-4 h-4 text-slate-400 absolute left-3 top-2.5" />
                <input
                  type="text"
                  placeholder="Cari nama, NIK, atau nomor anggota..."
                  value={searchAnggota}
                  onChange={(e) => { setSearchAnggota(e.target.value); loadAnggota(e.target.value, statusAnggota); }}
                  className="w-full pl-9 pr-3 py-2 rounded-xl border border-slate-300 bg-white text-sm"
                />
              </div>
              <select
                value={statusAnggota}
                onChange={(e) => { setStatusAnggota(e.target.value); loadAnggota(searchAnggota, e.target.value); }}
                className="px-3 py-2 rounded-xl border border-slate-300 bg-white text-sm"
              >
                <option value="">Semua Status</option>
                <option value="Menunggu">Menunggu</option>
                <option value="Aktif">Aktif</option>
                <option value="Keluar">Keluar</option>
              </select>
            </div>

            <div className="bg-white rounded-2xl border border-slate-200 overflow-x-auto shadow-sm">
              <table className="w-full text-sm">
                <thead className="bg-slate-50 text-xs uppercase text-slate-600">
                  <tr>
                    <th className="px-4 py-3 text-left">No. Anggota & Nama</th>
                    <th className="px-4 py-3 text-left">NIK & Kontak</th>
                    <th className="px-4 py-3 text-right">Total Simpanan</th>
                    <th className="px-4 py-3 text-center">Status</th>
                    <th className="px-4 py-3 text-center">Aksi</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {anggota.map((a) => (
                    <tr key={a.id} className="hover:bg-slate-50/70">
                      <td className="px-4 py-3">
                        <div className="font-mono text-xs text-slate-400">{a.noAnggota}</div>
                        <div className="font-bold text-slate-900">{a.namaLengkap}</div>
                        <div className="text-xs text-slate-500">{a.alamat}</div>
                      </td>
                      <td className="px-4 py-3 text-xs">
                        <div>NIK: {a.nik}</div>
                        <div className="text-slate-500">{a.email} • {a.noTelepon}</div>
                      </td>
                      <td className="px-4 py-3 text-right font-bold text-emerald-800">{formatRupiah(a.totalSimpanan)}</td>
                      <td className="px-4 py-3 text-center">
                        <span className={`px-2.5 py-1 rounded-full text-xs font-bold ${
                          a.status === 'Aktif' ? 'bg-emerald-100 text-emerald-800' :
                          a.status === 'Menunggu' ? 'bg-amber-100 text-amber-800' : 'bg-slate-200 text-slate-600'
                        }`}>
                          {a.status}
                        </span>
                      </td>
                      <td className="px-4 py-3 text-center">
                        {a.status === 'Menunggu' ? (
                          <button
                            onClick={() => handleAktivasi(a.id)}
                            className="px-3 py-1.5 rounded-lg bg-emerald-700 text-white text-xs font-semibold hover:bg-emerald-800 inline-flex items-center gap-1 cursor-pointer"
                          >
                            <CheckCircle2 className="w-3.5 h-3.5" /> Aktivasi & Buka Rekening
                          </button>
                        ) : (
                          <span className="text-xs text-slate-400">Terverifikasi ({formatTanggal(a.tanggalGabung)})</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* MENU 3: SIMPANAN & GENERATE BUNGA */}
        {menu === 'simpanan' && (
          <div className="space-y-6">
            <div className="grid lg:grid-cols-3 gap-6">
              {/* Form Setor / Tarik */}
              <form onSubmit={handleSubmitTransaksi} className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm space-y-3">
                <h2 className="font-bold text-slate-900">Input Setor / Tarik Simpanan</h2>
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Pilih Rekening</label>
                  <select
                    value={formTrx.rekeningSimpananId}
                    onChange={(e) => setFormTrx({ ...formTrx, rekeningSimpananId: e.target.value })}
                    className="w-full px-3 py-2 rounded-xl border border-slate-300 text-xs"
                    required
                  >
                    {rekening.map((r) => (
                      <option key={r.id} value={r.id}>
                        {r.noRekening} — {r.namaAnggota} ({r.namaProduk}: {formatRupiah(r.saldo)})
                      </option>
                    ))}
                  </select>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-slate-600 mb-1">Jenis</label>
                    <select
                      value={formTrx.jenisTransaksi}
                      onChange={(e) => setFormTrx({ ...formTrx, jenisTransaksi: e.target.value })}
                      className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                    >
                      <option value="Setor">Setor (Kredit)</option>
                      <option value="Tarik">Tarik (Debet)</option>
                    </select>
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-slate-600 mb-1">Nominal (Rp)</label>
                    <input
                      type="number"
                      min="1000"
                      value={formTrx.nominal}
                      onChange={(e) => setFormTrx({ ...formTrx, nominal: e.target.value })}
                      className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                      required
                    />
                  </div>
                </div>
                <input
                  type="text"
                  placeholder="Keterangan (opsional)"
                  value={formTrx.keterangan}
                  onChange={(e) => setFormTrx({ ...formTrx, keterangan: e.target.value })}
                  className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                />
                <button
                  type="submit"
                  disabled={busy || rekening.length === 0}
                  className="w-full py-2.5 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 cursor-pointer disabled:opacity-50"
                >
                  Proses Transaksi
                </button>
              </form>

              {/* Daftar Rekening + Generate Bunga */}
              <div className="lg:col-span-2 bg-white rounded-2xl border border-slate-200 overflow-hidden shadow-sm flex flex-col">
                <div className="p-4 border-b border-slate-100 flex flex-wrap justify-between items-center gap-2">
                  <span className="font-bold text-slate-900">Daftar Rekening Simpanan</span>
                  <button
                    onClick={handleGenerateBunga}
                    disabled={busy}
                    className="px-3.5 py-2 rounded-xl bg-amber-400 text-slate-950 text-xs font-bold hover:bg-amber-300 inline-flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
                  >
                    <Sparkles className="w-3.5 h-3.5" /> Generate Bunga Bulanan (Simp. Umum)
                  </button>
                </div>
                <div className="overflow-x-auto">
                  <table className="w-full text-xs">
                    <thead className="bg-slate-50 uppercase text-slate-600">
                      <tr>
                        <th className="px-3 py-2.5 text-left">No. Rekening</th>
                        <th className="px-3 py-2.5 text-left">Anggota</th>
                        <th className="px-3 py-2.5 text-left">Produk</th>
                        <th className="px-3 py-2.5 text-right">Saldo</th>
                      </tr>
                    </thead>
                    <tbody className="divide-y divide-slate-100">
                      {rekening.map((r) => (
                        <tr key={r.id}>
                          <td className="px-3 py-2.5 font-mono">{r.noRekening}</td>
                          <td className="px-3 py-2.5 font-semibold">{r.namaAnggota}</td>
                          <td className="px-3 py-2.5">
                            {r.namaProduk}{' '}
                            <span className="text-[10px] px-1.5 py-0.5 rounded bg-slate-100 text-slate-600">{r.kategori}</span>
                          </td>
                          <td className="px-3 py-2.5 text-right font-bold text-emerald-800">{formatRupiah(r.saldo)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            </div>

            {/* Mutasi Terbaru */}
            <div className="bg-white rounded-2xl border border-slate-200 overflow-x-auto shadow-sm">
              <div className="p-4 border-b border-slate-100 font-bold text-slate-900">Mutasi Transaksi Terbaru</div>
              <table className="w-full text-xs">
                <thead className="bg-slate-50 uppercase text-slate-600">
                  <tr>
                    <th className="px-3 py-2.5 text-left">Tanggal</th>
                    <th className="px-3 py-2.5 text-left">Kode</th>
                    <th className="px-3 py-2.5 text-left">Anggota & Rekening</th>
                    <th className="px-3 py-2.5 text-center">Jenis</th>
                    <th className="px-3 py-2.5 text-right">Nominal</th>
                    <th className="px-3 py-2.5 text-right">Saldo Akhir</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {transaksi.map((t) => (
                    <tr key={t.id}>
                      <td className="px-3 py-2.5 whitespace-nowrap">{formatTanggal(t.tanggalTransaksi)}</td>
                      <td className="px-3 py-2.5 font-mono text-slate-500">{t.kodeTransaksi}</td>
                      <td className="px-3 py-2.5"><strong>{t.namaAnggota}</strong> ({t.noRekening})</td>
                      <td className="px-3 py-2.5 text-center font-bold">{t.jenisTransaksi}</td>
                      <td className={`px-3 py-2.5 text-right font-bold ${t.jenisTransaksi === 'Tarik' ? 'text-red-600' : 'text-emerald-700'}`}>
                        {t.jenisTransaksi === 'Tarik' ? '-' : '+'}{formatRupiah(t.nominal)}
                      </td>
                      <td className="px-3 py-2.5 text-right font-semibold">{formatRupiah(t.saldoSesudah)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* MENU 4, 5, 6, 7 */}
        {menu === 'pinjaman' && <TabPinjaman showNotif={showNotif} onDataChanged={loadDashboard} />}
        {menu === 'shu' && <TabShu showNotif={showNotif} />}
        {menu === 'laporan' && <TabLaporan showNotif={showNotif} />}
        {menu === 'profil' && <TabProfil showNotif={showNotif} />}
      </main>
    </div>
  );
}