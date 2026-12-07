import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  Building2, LogOut, Wallet, PiggyBank, Landmark, Award,
  PlusCircle, Home, RefreshCw, ArrowDownLeft, ArrowUpRight, Sparkles
} from 'lucide-react';
import api, { formatRupiah, formatTanggal } from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function PortalAnggotaPage() {
  const { logout } = useAuth();
  const [data, setData] = useState(null);
  const [mutasi, setMutasi] = useState([]);
  const [produkPinjaman, setProdukPinjaman] = useState([]);
  const [selectedRekeningId, setSelectedRekeningId] = useState('');
  const [tab, setTab] = useState('rekening'); // 'rekening' | 'pinjaman' | 'ajukan' | 'shu'
  const [loading, setLoading] = useState(true);
  const [notif, setNotif] = useState({ tipe: '', teks: '' });

  // Form Ajukan Pinjaman
  const [formPinjam, setFormPinjam] = useState({
    produkPinjamanId: '',
    jumlahPokok: 3000000,
    tenorBulan: 12,
    tujuanPinjaman: '',
    jenisAgunan: 'Tanpa Agunan',
    keteranganAgunan: '',
    nilaiTaksiranAgunan: 0,
  });
  const [submitting, setSubmitting] = useState(false);

  const loadSemuaData = async (rekeningIdFilter = selectedRekeningId) => {
    setLoading(true);
    try {
      const [resRingkasan, resMutasi, resProduk] = await Promise.all([
        api.get('/portal/ringkasan'),
        api.get('/portal/mutasi', { params: rekeningIdFilter ? { rekeningId: rekeningIdFilter } : {} }),
        api.get('/publik/produk'),
      ]);
      setData(resRingkasan.data);
      setMutasi(resMutasi.data);
      const listProduk = resProduk.data.produkPinjaman || [];
      setProdukPinjaman(listProduk);
      if (listProduk.length > 0 && !formPinjam.produkPinjamanId) {
        setFormPinjam((prev) => ({ ...prev, produkPinjamanId: listProduk[0].id }));
      }
    } catch (err) {
      setNotif({ tipe: 'error', teks: err.response?.data?.pesan || 'Gagal memuat data portal anggota.' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadSemuaData('');
  }, []);

  const handleFilterRekening = async (rekeningId) => {
    setSelectedRekeningId(rekeningId);
    try {
      const res = await api.get('/portal/mutasi', {
        params: rekeningId ? { rekeningId } : {},
      });
      setMutasi(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  const handleAjukanPinjaman = async (e) => {
    e.preventDefault();
    setNotif({ tipe: '', teks: '' });
    setSubmitting(true);
    try {
      const res = await api.post('/portal/ajukan-pinjaman', {
        produkPinjamanId: Number(formPinjam.produkPinjamanId),
        jumlahPokok: Number(formPinjam.jumlahPokok),
        tenorBulan: Number(formPinjam.tenorBulan),
        tujuanPinjaman: formPinjam.tujuanPinjaman,
        jenisAgunan: formPinjam.jenisAgunan,
        keteranganAgunan: formPinjam.keteranganAgunan || null,
        nilaiTaksiranAgunan: Number(formPinjam.nilaiTaksiranAgunan || 0),
      });
      setNotif({
        tipe: 'sukses',
        teks: `${res.data.pesan} No. Pinjaman: ${res.data.noPinjaman} (Estimasi cicilan ${formatRupiah(res.data.totalAngsuranPerBulan)}/bln).`,
      });
      setFormPinjam((prev) => ({
        ...prev,
        tujuanPinjaman: '',
        keteranganAgunan: '',
        nilaiTaksiranAgunan: 0,
      }));
      await loadSemuaData();
      setTab('pinjaman');
    } catch (err) {
      setNotif({ tipe: 'error', teks: err.response?.data?.pesan || 'Gagal mengirim pengajuan pinjaman.' });
    } finally {
      setSubmitting(false);
    }
  };

  if (loading && !data) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 text-slate-600">
        Memuat Portal Anggota...
      </div>
    );
  }

  const profil = data?.profil;
  const saldo = data?.ringkasanSaldo;

  return (
    <div className="min-h-screen bg-slate-50 text-slate-800">
      {/* Top Navbar */}
      <header className="bg-emerald-900 text-white shadow-sm">
        <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between">
          <div className="flex items-center gap-2.5">
            <Building2 className="w-6 h-6 text-amber-300" />
            <div>
              <div className="font-bold text-sm leading-tight">Portal Anggota</div>
              <div className="text-[11px] text-emerald-200">{profil?.noAnggota} • {profil?.namaLengkap}</div>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <span className={`px-2.5 py-1 rounded-full text-xs font-semibold ${
              profil?.status === 'Aktif' ? 'bg-emerald-500/20 text-emerald-200 border border-emerald-400/30' : 'bg-amber-400/20 text-amber-200 border border-amber-400/30'
            }`}>
              Status: {profil?.status}
            </span>
            <Link to="/" className="p-2 rounded-lg hover:bg-white/10" title="Halaman Publik">
              <Home className="w-4 h-4" />
            </Link>
            <button onClick={() => loadSemuaData()} className="p-2 rounded-lg hover:bg-white/10 cursor-pointer" title="Refresh Data">
              <RefreshCw className="w-4 h-4" />
            </button>
            <button onClick={logout} className="px-3 py-1.5 rounded-lg bg-white/10 hover:bg-red-600 text-xs font-medium flex items-center gap-1.5 cursor-pointer transition">
              <LogOut className="w-3.5 h-3.5" /> Keluar
            </button>
          </div>
        </div>
      </header>

      <main className="max-w-6xl mx-auto px-4 py-8 space-y-6">
        {/* Banner jika masih Menunggu verifikasi Admin */}
        {profil?.status !== 'Aktif' && (
          <div className="p-4 rounded-2xl bg-amber-50 border border-amber-200 text-amber-900 text-sm">
            <strong>Akun Menunggu Verifikasi:</strong> Pengurus koperasi belum mengaktifkan keanggotaan Anda. Setelah diaktifkan Admin, 3 rekening simpanan (Pokok, Wajib, Sukarela) akan terbuka otomatis dan Anda dapat mengajukan pinjaman.
          </div>
        )}

        {/* Notifikasi */}
        {notif.teks && (
          <div className={`p-4 rounded-2xl text-sm border ${
            notif.tipe === 'sukses' ? 'bg-emerald-50 border-emerald-200 text-emerald-800' : 'bg-red-50 border-red-200 text-red-700'
          }`}>
            {notif.teks}
          </div>
        )}

        {/* 4 Kartu KPI */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
            <div className="flex items-center justify-between text-slate-500 text-xs mb-2">
              <span>Total Semua Simpanan</span>
              <Wallet className="w-4 h-4 text-emerald-600" />
            </div>
            <div className="text-2xl font-bold text-slate-900">{formatRupiah(saldo?.totalSemuaSimpanan)}</div>
          </div>

          <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
            <div className="flex items-center justify-between text-slate-500 text-xs mb-2">
              <span>Modal / Saham (SP + SW)</span>
              <Award className="w-4 h-4 text-amber-500" />
            </div>
            <div className="text-2xl font-bold text-emerald-800">{formatRupiah(saldo?.totalSimpananModal)}</div>
          </div>

          <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
            <div className="flex items-center justify-between text-slate-500 text-xs mb-2">
              <span>Simpanan Umum</span>
              <PiggyBank className="w-4 h-4 text-teal-600" />
            </div>
            <div className="text-2xl font-bold text-teal-800">{formatRupiah(saldo?.totalSimpananUmum)}</div>
          </div>

          <div className="bg-white rounded-2xl p-5 border border-slate-200 shadow-sm">
            <div className="flex items-center justify-between text-slate-500 text-xs mb-2">
              <span>Sisa Pokok Pinjaman</span>
              <Landmark className="w-4 h-4 text-blue-600" />
            </div>
            <div className="text-2xl font-bold text-blue-900">{formatRupiah(saldo?.totalSisaPinjaman)}</div>
          </div>
        </div>

        {/* Navigasi Tab */}
        <div className="flex flex-wrap gap-2 border-b border-slate-200 pb-3">
          {[
            { id: 'rekening', label: 'Rekening & Mutasi' },
            { id: 'pinjaman', label: `Pinjaman Saya (${data?.daftarPinjaman?.length || 0})` },
            { id: 'ajukan', label: '+ Ajukan Pinjaman' },
            { id: 'shu', label: 'Indeks Saham & SHU' },
          ].map((t) => (
            <button
              key={t.id}
              onClick={() => setTab(t.id)}
              className={`px-4 py-2 rounded-xl text-sm font-semibold transition cursor-pointer ${
                tab === t.id
                  ? 'bg-emerald-700 text-white shadow-sm'
                  : 'bg-white text-slate-600 border border-slate-200 hover:bg-slate-100'
              }`}
            >
              {t.label}
            </button>
          ))}
        </div>

        {/* TAB 1: REKENING & MUTASI */}
        {tab === 'rekening' && (
          <div className="space-y-6">
            <div>
              <div className="flex items-center justify-between mb-3">
                <h2 className="font-bold text-slate-800">Daftar Rekening Simpanan</h2>
                {selectedRekeningId && (
                  <button
                    onClick={() => handleFilterRekening('')}
                    className="text-xs text-emerald-700 font-semibold hover:underline cursor-pointer"
                  >
                    Tampilkan Mutasi Semua Rekening
                  </button>
                )}
              </div>

              <div className="grid md:grid-cols-3 gap-4">
                {data?.rekeningSimpanan?.length === 0 ? (
                  <div className="col-span-3 bg-white p-6 rounded-2xl border border-slate-200 text-center text-sm text-slate-500">
                    Belum ada rekening aktif.
                  </div>
                ) : (
                  data?.rekeningSimpanan?.map((rek) => {
                    const active = String(selectedRekeningId) === String(rek.id);
                    return (
                      <div
                        key={rek.id}
                        onClick={() => handleFilterRekening(active ? '' : rek.id)}
                        className={`p-5 rounded-2xl border cursor-pointer transition ${
                          active
                            ? 'bg-emerald-50 border-emerald-500 ring-2 ring-emerald-200'
                            : 'bg-white border-slate-200 hover:border-emerald-300'
                        }`}
                      >
                        <div className="flex items-center justify-between mb-2">
                          <span className={`px-2 py-0.5 rounded text-[11px] font-bold ${
                            rek.kategori === 'Anggota' ? 'bg-amber-100 text-amber-800' : 'bg-emerald-100 text-emerald-800'
                          }`}>
                            {rek.kategori === 'Anggota' ? 'Modal Anggota' : `Umum • ${rek.bungaPersen}%/thn`}
                          </span>
                          <span className="text-xs font-mono text-slate-400">{rek.noRekening}</span>
                        </div>
                        <div className="font-bold text-slate-900">{rek.namaProduk}</div>
                        <div className="text-xl font-bold text-emerald-800 mt-2">{formatRupiah(rek.saldo)}</div>
                        <div className="text-[11px] text-slate-400 mt-2">
                          {active ? '✓ Menampilkan mutasi rekening ini' : 'Klik untuk filter mutasi'}
                        </div>
                      </div>
                    );
                  })
                )}
              </div>
            </div>

            {/* Tabel Mutasi */}
            <div className="bg-white rounded-2xl border border-slate-200 overflow-hidden shadow-sm">
              <div className="p-4 border-b border-slate-100 font-bold text-slate-800">
                Riwayat Mutasi Transaksi
              </div>
              <div className="overflow-x-auto">
                <table className="w-full text-sm">
                  <thead className="bg-slate-50 text-slate-600 text-xs uppercase">
                    <tr>
                      <th className="px-4 py-3 text-left">Tanggal</th>
                      <th className="px-4 py-3 text-left">Rekening</th>
                      <th className="px-4 py-3 text-left">Jenis</th>
                      <th className="px-4 py-3 text-right">Nominal</th>
                      <th className="px-4 py-3 text-right">Saldo Akhir</th>
                      <th className="px-4 py-3 text-left">Keterangan</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {mutasi.length === 0 ? (
                      <tr>
                        <td colSpan={6} className="px-4 py-8 text-center text-slate-400">Belum ada transaksi.</td>
                      </tr>
                    ) : (
                      mutasi.map((m) => (
                        <tr key={m.id} className="hover:bg-slate-50/70">
                          <td className="px-4 py-3 text-xs text-slate-500 whitespace-nowrap">{formatTanggal(m.tanggalTransaksi)}</td>
                          <td className="px-4 py-3">
                            <div className="font-medium text-slate-800">{m.namaProduk}</div>
                            <div className="text-[11px] font-mono text-slate-400">{m.noRekening}</div>
                          </td>
                          <td className="px-4 py-3">
                            <span className={`inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-xs font-semibold ${
                              m.jenisTransaksi === 'Setor' ? 'bg-emerald-100 text-emerald-700' :
                              m.jenisTransaksi === 'Bunga' ? 'bg-blue-100 text-blue-700' : 'bg-red-100 text-red-700'
                            }`}>
                              {m.jenisTransaksi === 'Setor' && <ArrowDownLeft className="w-3 h-3" />}
                              {m.jenisTransaksi === 'Tarik' && <ArrowUpRight className="w-3 h-3" />}
                              {m.jenisTransaksi === 'Bunga' && <Sparkles className="w-3 h-3" />}
                              {m.jenisTransaksi}
                            </span>
                          </td>
                          <td className={`px-4 py-3 text-right font-semibold ${m.jenisTransaksi === 'Tarik' ? 'text-red-600' : 'text-emerald-700'}`}>
                            {m.jenisTransaksi === 'Tarik' ? '-' : '+'}{formatRupiah(m.nominal)}
                          </td>
                          <td className="px-4 py-3 text-right font-medium text-slate-800">{formatRupiah(m.saldoSesudah)}</td>
                          <td className="px-4 py-3 text-xs text-slate-500">{m.keterangan}</td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        )}

        {/* TAB 2: PINJAMAN SAYA */}
        {tab === 'pinjaman' && (
          <div className="space-y-4">
            {data?.daftarPinjaman?.length === 0 ? (
              <div className="bg-white rounded-2xl p-10 border border-slate-200 text-center space-y-3">
                <p className="text-slate-500 text-sm">Anda belum memiliki pengajuan atau pinjaman aktif.</p>
                <button
                  onClick={() => setTab('ajukan')}
                  className="px-4 py-2 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 cursor-pointer"
                >
                  Ajukan Pinjaman Sekarang
                </button>
              </div>
            ) : (
              data?.daftarPinjaman?.map((p) => (
                <div key={p.id} className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm">
                  <div className="flex flex-wrap items-center justify-between gap-2 mb-4">
                    <div>
                      <span className="text-xs font-mono text-slate-400">{p.noPinjaman}</span>
                      <h3 className="text-lg font-bold text-slate-900">{p.namaProduk}</h3>
                    </div>
                    <span className={`px-3 py-1 rounded-full text-xs font-bold ${
                      p.status === 'Aktif' ? 'bg-blue-100 text-blue-800' :
                      p.status === 'Lunas' ? 'bg-emerald-100 text-emerald-800' :
                      p.status === 'Ditolak' ? 'bg-red-100 text-red-700' : 'bg-amber-100 text-amber-800'
                    }`}>
                      {p.status}
                    </span>
                  </div>

                  <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm border-y border-slate-100 py-4">
                    <div>
                      <span className="text-xs text-slate-400 block">Plafon Pokok</span>
                      <span className="font-bold">{formatRupiah(p.jumlahPokok)}</span>
                    </div>
                    <div>
                      <span className="text-xs text-slate-400 block">Sisa Pokok</span>
                      <span className="font-bold text-blue-800">{formatRupiah(p.sisaPokok)}</span>
                    </div>
                    <div>
                      <span className="text-xs text-slate-400 block">Angsuran / Bulan</span>
                      <span className="font-bold text-emerald-700">{formatRupiah(p.totalAngsuranPerBulan)}</span>
                    </div>
                    <div>
                      <span className="text-xs text-slate-400 block">Tenor & Bunga</span>
                      <span className="font-semibold">{p.tenorBulan} bln ({p.bungaPersen}%/bln)</span>
                    </div>
                  </div>

                  <div className="flex flex-wrap justify-between gap-2 text-xs text-slate-500 mt-3">
                    <span>Tujuan: <strong>{p.tujuanPinjaman}</strong> • Agunan: <strong>{p.jenisAgunan}</strong></span>
                    <span>Jatuh Tempo Berikutnya: <strong>{formatTanggal(p.tanggalJatuhTempoBerikutnya)}</strong></span>
                  </div>
                </div>
              ))
            )}
          </div>
        )}

        {/* TAB 3: FORM AJUKAN PINJAMAN */}
        {tab === 'ajukan' && (
          <div className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm max-w-2xl">
            <div className="flex items-center gap-2 mb-5">
              <PlusCircle className="w-5 h-5 text-emerald-700" />
              <h2 className="text-lg font-bold text-slate-900">Formulir Pengajuan Pinjaman</h2>
            </div>

            <form onSubmit={handleAjukanPinjaman} className="space-y-4">
              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">Produk Pinjaman</label>
                <select
                  value={formPinjam.produkPinjamanId}
                  onChange={(e) => setFormPinjam({ ...formPinjam, produkPinjamanId: e.target.value })}
                  className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                  required
                >
                  {produkPinjaman.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.nama} ({p.bungaPersen}%/bln {p.tipeBunga} • Plafon {formatRupiah(p.plafonMin)} - {formatRupiah(p.plafonMax)})
                    </option>
                  ))}
                </select>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Jumlah Pokok (Rp)</label>
                  <input
                    type="number"
                    min="500000"
                    step="100000"
                    value={formPinjam.jumlahPokok}
                    onChange={(e) => setFormPinjam({ ...formPinjam, jumlahPokok: e.target.value })}
                    className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                    required
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Tenor (Bulan)</label>
                  <input
                    type="number"
                    min="1"
                    max="60"
                    value={formPinjam.tenorBulan}
                    onChange={(e) => setFormPinjam({ ...formPinjam, tenorBulan: e.target.value })}
                    className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                    required
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">Tujuan Pinjaman</label>
                <input
                  type="text"
                  placeholder="Contoh: Tambahan modal usaha warung / Renovasi rumah"
                  value={formPinjam.tujuanPinjaman}
                  onChange={(e) => setFormPinjam({ ...formPinjam, tujuanPinjaman: e.target.value })}
                  className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                  required
                />
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Jenis Agunan / Jaminan</label>
                  <select
                    value={formPinjam.jenisAgunan}
                    onChange={(e) => setFormPinjam({ ...formPinjam, jenisAgunan: e.target.value })}
                    className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                  >
                    <option value="Tanpa Agunan">Tanpa Agunan</option>
                    <option value="BPKB Motor">BPKB Motor</option>
                    <option value="BPKB Mobil">BPKB Mobil</option>
                    <option value="Sertifikat (SHM/SHGB)">Sertifikat (SHM/SHGB)</option>
                  </select>
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Nilai Taksiran Agunan (Rp)</label>
                  <input
                    type="number"
                    min="0"
                    value={formPinjam.nilaiTaksiranAgunan}
                    onChange={(e) => setFormPinjam({ ...formPinjam, nilaiTaksiranAgunan: e.target.value })}
                    className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">Keterangan Agunan (Opsional)</label>
                <input
                  type="text"
                  placeholder="Misal: BPKB Honda Vario 2023 A/N sendiri"
                  value={formPinjam.keteranganAgunan}
                  onChange={(e) => setFormPinjam({ ...formPinjam, keteranganAgunan: e.target.value })}
                  className="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 text-sm"
                />
              </div>

              <button
                type="submit"
                disabled={submitting || profil?.status !== 'Aktif'}
                className="w-full py-3 rounded-xl bg-emerald-700 text-white font-semibold hover:bg-emerald-800 transition cursor-pointer disabled:opacity-50"
              >
                {submitting ? 'Mengirim Pengajuan...' : 'Kirim Pengajuan Pinjaman'}
              </button>
            </form>
          </div>
        )}

        {/* TAB 4: INDEKS SAHAM & SHU */}
        {tab === 'shu' && (
          <div className="bg-white rounded-2xl border border-slate-200 overflow-hidden shadow-sm">
            <div className="p-5 border-b border-slate-100">
              <h2 className="font-bold text-slate-900">Indeks Saham & Riwayat Pembagian SHU</h2>
              <p className="text-xs text-slate-500 mt-1">
                Keuntungan khusus Anggota Resmi: kepemilikan Simpanan Pokok & Wajib membentuk Indeks Saham Anda untuk pembagian Sisa Hasil Usaha (SHU) tahunan.
              </p>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead className="bg-slate-50 text-slate-600 text-xs uppercase">
                  <tr>
                    <th className="px-4 py-3 text-center">Tahun Buku</th>
                    <th className="px-4 py-3 text-right">Total Modal (SP+SW)</th>
                    <th className="px-4 py-3 text-center">Indeks Saham</th>
                    <th className="px-4 py-3 text-right">SHU Jasa Modal</th>
                    <th className="px-4 py-3 text-right">SHU Jasa Usaha</th>
                    <th className="px-4 py-3 text-right">Total SHU Diterima</th>
                    <th className="px-4 py-3 text-center">Status</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {data?.riwayatShu?.length === 0 ? (
                    <tr>
                      <td colSpan={7} className="px-4 py-8 text-center text-slate-400">
                        Belum ada perhitungan SHU tahunan dari pengurus koperasi.
                      </td>
                    </tr>
                  ) : (
                    data?.riwayatShu?.map((s) => (
                      <tr key={s.tahunBuku} className="hover:bg-slate-50/70">
                        <td className="px-4 py-3 text-center font-bold">{s.tahunBuku}</td>
                        <td className="px-4 py-3 text-right">{formatRupiah(s.totalSimpananModal)}</td>
                        <td className="px-4 py-3 text-center">
                          <span className="px-2.5 py-1 rounded-full bg-amber-100 text-amber-800 text-xs font-bold">
                            {s.indeksSahamPersen}%
                          </span>
                        </td>
                        <td className="px-4 py-3 text-right">{formatRupiah(s.shuJasaModal)}</td>
                        <td className="px-4 py-3 text-right">{formatRupiah(s.shuJasaUsaha)}</td>
                        <td className="px-4 py-3 text-right font-bold text-emerald-700">{formatRupiah(s.totalShuDiterima)}</td>
                        <td className="px-4 py-3 text-center">
                          <span className={`px-2.5 py-0.5 rounded-full text-xs font-semibold ${
                            s.status === 'Dibagikan' ? 'bg-emerald-100 text-emerald-800' : 'bg-slate-100 text-slate-700'
                          }`}>
                            {s.status}
                          </span>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </main>
    </div>
  );
}