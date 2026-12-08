import { useEffect, useState } from 'react';
import { useOutletContext } from 'react-router-dom';
import { CheckCircle2, Sparkles, Search, RefreshCw } from 'lucide-react';
import api, { formatRupiah, formatTanggal } from '../../services/api';

// 1. HALAMAN /admin (Dashboard Ringkasan)
export function DashboardPage() {
  const { stats, refreshBadges } = useOutletContext();

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-bold text-slate-900">Dashboard Ringkasan Koperasi</h1>
        <button
          onClick={refreshBadges}
          className="px-3 py-1.5 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 inline-flex items-center gap-1.5 cursor-pointer"
        >
          <RefreshCw className="w-3.5 h-3.5" /> Refresh
        </button>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
          <div className="text-xs text-slate-500">Anggota Aktif</div>
          <div className="text-3xl font-bold text-emerald-800 mt-1">{stats?.totalAnggotaAktif ?? 0}</div>
          <div className="text-xs text-amber-600 mt-2">{stats?.totalAnggotaMenunggu ?? 0} menunggu verifikasi</div>
        </div>
        <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
          <div className="text-xs text-slate-500">Total Dana Simpanan</div>
          <div className="text-2xl font-bold text-slate-900 mt-1">{formatRupiah(stats?.totalDanaKelolaan)}</div>
          <div className="text-xs text-slate-500 mt-2">Modal: {formatRupiah(stats?.totalSimpananAnggota)}</div>
        </div>
        <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
          <div className="text-xs text-slate-500">Simpanan Umum</div>
          <div className="text-2xl font-bold text-teal-800 mt-1">{formatRupiah(stats?.totalSimpananUmum)}</div>
          <div className="text-xs text-slate-500 mt-2">Tabungan berbunga anggota</div>
        </div>
        <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
          <div className="text-xs text-slate-500">Outstanding Pinjaman ({stats?.totalPinjamanAktif ?? 0})</div>
          <div className="text-2xl font-bold text-blue-900 mt-1">{formatRupiah(stats?.totalSisaPokokPinjaman)}</div>
          <div className="text-xs text-amber-600 mt-2">{stats?.totalPengajuanMenunggu ?? 0} pengajuan menunggu</div>
        </div>
      </div>
    </div>
  );
}

// 2. HALAMAN /admin/anggota (Master Anggota)
export function AnggotaPage() {
  const { showNotif, refreshBadges } = useOutletContext();
  const [anggota, setAnggota] = useState([]);
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('');

  const loadAnggota = async (q = search, st = status) => {
    const res = await api.get('/anggota', {
      params: { ...(q ? { search: q } : {}), ...(st ? { status: st } : {}) },
    });
    setAnggota(res.data);
  };

  useEffect(() => {
    loadAnggota();
  }, []);

  const handleAktivasi = async (id) => {
    try {
      const res = await api.put(`/anggota/${id}/aktivasi`);
      showNotif('sukses', `${res.data.pesan} Rekening dibuka: ${res.data.rekeningOtomatisDibuat.join(', ')}`);
      loadAnggota();
      refreshBadges();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal aktivasi anggota.');
    }
  };

  return (
    <div className="space-y-4">
      <h1 className="text-xl font-bold text-slate-900">Master Anggota</h1>
      <div className="flex flex-wrap gap-3">
        <div className="relative flex-1 min-w-[220px]">
          <Search className="w-4 h-4 text-slate-400 absolute left-3 top-2.5" />
          <input
            type="text"
            placeholder="Cari nama, NIK, atau nomor anggota..."
            value={search}
            onChange={(e) => { setSearch(e.target.value); loadAnggota(e.target.value, status); }}
            className="w-full pl-9 pr-3 py-2 rounded-xl border border-slate-300 bg-white text-sm"
          />
        </div>
        <select
          value={status}
          onChange={(e) => { setStatus(e.target.value); loadAnggota(search, e.target.value); }}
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
                  }`}>{a.status}</span>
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
                    <span className="text-xs text-slate-400">Aktif sejak {formatTanggal(a.tanggalGabung)}</span>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

// 3. HALAMAN /admin/simpanan (Simpanan & Generate Bunga)
export function SimpananPage() {
  const { showNotif, refreshBadges } = useOutletContext();
  const [rekening, setRekening] = useState([]);
  const [transaksi, setTransaksi] = useState([]);
  const [formTrx, setFormTrx] = useState({ rekeningSimpananId: '', jenisTransaksi: 'Setor', nominal: 100000, keterangan: '' });
  const [busy, setBusy] = useState(false);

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
    loadSimpanan();
  }, []);

  const handleSubmit = async (e) => {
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
      refreshBadges();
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
      refreshBadges();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal generate bunga.');
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="space-y-6">
      <h1 className="text-xl font-bold text-slate-900">Simpanan & Generate Bunga Bulanan</h1>
      <div className="grid lg:grid-cols-3 gap-6">
        <form onSubmit={handleSubmit} className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm space-y-3">
          <h2 className="font-bold text-slate-900">Input Setor / Tarik</h2>
          <select value={formTrx.rekeningSimpananId} onChange={(e) => setFormTrx({ ...formTrx, rekeningSimpananId: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-xs" required>
            {rekening.map((r) => (
              <option key={r.id} value={r.id}>{r.noRekening} — {r.namaAnggota} ({r.namaProduk}: {formatRupiah(r.saldo)})</option>
            ))}
          </select>
          <div className="grid grid-cols-2 gap-3">
            <select value={formTrx.jenisTransaksi} onChange={(e) => setFormTrx({ ...formTrx, jenisTransaksi: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm">
              <option value="Setor">Setor (Kredit)</option>
              <option value="Tarik">Tarik (Debet)</option>
            </select>
            <input type="number" min="1000" value={formTrx.nominal} onChange={(e) => setFormTrx({ ...formTrx, nominal: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
          </div>
          <input type="text" placeholder="Keterangan (opsional)" value={formTrx.keterangan} onChange={(e) => setFormTrx({ ...formTrx, keterangan: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" />
          <button type="submit" disabled={busy || rekening.length === 0} className="w-full py-2.5 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 cursor-pointer disabled:opacity-50">
            Proses Transaksi
          </button>
        </form>

        <div className="lg:col-span-2 bg-white rounded-2xl border border-slate-200 overflow-hidden shadow-sm">
          <div className="p-4 border-b border-slate-100 flex flex-wrap justify-between items-center gap-2">
            <span className="font-bold text-slate-900">Daftar Rekening Simpanan</span>
            <button onClick={handleGenerateBunga} disabled={busy} className="px-3.5 py-2 rounded-xl bg-amber-400 text-slate-950 text-xs font-bold hover:bg-amber-300 inline-flex items-center gap-1.5 cursor-pointer disabled:opacity-50">
              <Sparkles className="w-3.5 h-3.5" /> Generate Bunga Bulanan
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
                    <td className="px-3 py-2.5">{r.namaProduk} <span className="text-[10px] px-1.5 py-0.5 rounded bg-slate-100">{r.kategori}</span></td>
                    <td className="px-3 py-2.5 text-right font-bold text-emerald-800">{formatRupiah(r.saldo)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>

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
  );
}