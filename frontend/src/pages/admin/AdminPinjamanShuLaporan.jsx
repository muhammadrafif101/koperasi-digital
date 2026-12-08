import { useEffect, useState } from 'react';
import {
  Check, X, CreditCard, Calculator, FileText, FileSpreadsheet, Save
} from 'lucide-react';
import api, { formatRupiah, formatTanggal } from '../../services/api';

// ============================================================================
// 1. TAB PINJAMAN & ANGSURAN (Approve/Tolak, Kolektibilitas 1-5, Bayar Cicilan)
// ============================================================================
export function TabPinjaman({ showNotif, onDataChanged }) {
  const [pinjaman, setPinjaman] = useState([]);
  const [filterStatus, setFilterStatus] = useState('');
  const [loading, setLoading] = useState(true);

  // Modal Bayar Angsuran
  const [bayarTarget, setBayarTarget] = useState(null);
  const [formBayar, setFormBayar] = useState({ bayarPokok: 0, bayarBunga: 0, bayarDenda: 0, keterangan: '' });
  const [saving, setSaving] = useState(false);

  const loadPinjaman = async (st = filterStatus) => {
    setLoading(true);
    try {
      const res = await api.get('/pinjaman', { params: st ? { status: st } : {} });
      setPinjaman(res.data);
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal memuat data pinjaman.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPinjaman(filterStatus);
  }, [filterStatus]);

  const handleAksiStatus = async (id, aksi) => {
    try {
      const res = await api.post(`/pinjaman/${id}/${aksi}`);
      showNotif('sukses', res.data.pesan);
      loadPinjaman();
      onDataChanged?.();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal memproses pinjaman.');
    }
  };

  const handleUbahKol = async (id, kol) => {
    try {
      const res = await api.put(`/pinjaman/${id}/kolektibilitas`, { kolektibilitas: Number(kol) });
      showNotif('sukses', res.data.pesan);
      loadPinjaman();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal mengubah kolektibilitas.');
    }
  };

  const bukaModalBayar = (p) => {
    setBayarTarget(p);
    const pokokDefault = Math.min(p.angsuranPokokPerBulan, p.sisaPokok);
    setFormBayar({
      bayarPokok: pokokDefault,
      bayarBunga: p.angsuranBungaPerBulan,
      bayarDenda: 0,
      keterangan: `Angsuran ke-${(p.jumlahAngsuranMasuk || 0) + 1}`,
    });
  };

  const handleSubmitBayar = async (e) => {
    e.preventDefault();
    if (!bayarTarget) return;
    setSaving(true);
    try {
      const res = await api.post(`/pinjaman/${bayarTarget.id}/angsuran`, {
        bayarPokok: Number(formBayar.bayarPokok),
        bayarBunga: Number(formBayar.bayarBunga),
        bayarDenda: Number(formBayar.bayarDenda),
        keterangan: formBayar.keterangan,
      });
      showNotif('sukses', `${res.data.pesan} (Kwitansi: ${res.data.noKwitansi})`);
      setBayarTarget(null);
      loadPinjaman();
      onDataChanged?.();
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal mencatat angsuran.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-lg font-bold text-slate-900">Manajemen Pinjaman & Angsuran</h2>
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value)}
          className="px-3 py-2 rounded-xl border border-slate-300 bg-white text-sm"
        >
          <option value="">Semua Status</option>
          <option value="Menunggu">Menunggu Approval</option>
          <option value="Aktif">Aktif</option>
          <option value="Lunas">Lunas</option>
          <option value="Ditolak">Ditolak</option>
        </select>
      </div>

      <div className="bg-white rounded-2xl border border-slate-200 overflow-x-auto shadow-sm">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 text-xs uppercase text-slate-600">
            <tr>
              <th className="px-4 py-3 text-left">Pinjaman & Anggota</th>
              <th className="px-4 py-3 text-right">Plafon / Sisa Pokok</th>
              <th className="px-4 py-3 text-left">Agunan</th>
              <th className="px-4 py-3 text-center">Status</th>
              <th className="px-4 py-3 text-center">Kolektibilitas</th>
              <th className="px-4 py-3 text-center">Aksi</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {loading ? (
              <tr><td colSpan={6} className="p-6 text-center text-slate-400">Memuat pinjaman...</td></tr>
            ) : pinjaman.length === 0 ? (
              <tr><td colSpan={6} className="p-6 text-center text-slate-400">Belum ada data pinjaman.</td></tr>
            ) : (
              pinjaman.map((p) => (
                <tr key={p.id} className="hover:bg-slate-50/70">
                  <td className="px-4 py-3">
                    <div className="font-mono text-xs text-slate-400">{p.noPinjaman}</div>
                    <div className="font-bold text-slate-900">{p.namaAnggota}</div>
                    <div className="text-xs text-slate-500">{p.namaProduk} • {p.tenorBulan} bln ({p.bungaPersen}%)</div>
                  </td>
                  <td className="px-4 py-3 text-right whitespace-nowrap">
                    <div className="font-semibold text-slate-800">{formatRupiah(p.jumlahPokok)}</div>
                    <div className="text-xs text-blue-700 font-bold">Sisa: {formatRupiah(p.sisaPokok)}</div>
                    <div className="text-[11px] text-slate-400">Cicilan: {formatRupiah(p.totalAngsuranPerBulan)}/bln</div>
                  </td>
                  <td className="px-4 py-3 text-xs">
                    <div className="font-medium text-slate-700">{p.jenisAgunan}</div>
                    <div className="text-slate-400">{formatRupiah(p.nilaiTaksiranAgunan)}</div>
                  </td>
                  <td className="px-4 py-3 text-center">
                    <span className={`px-2.5 py-1 rounded-full text-xs font-bold ${
                      p.status === 'Aktif' ? 'bg-blue-100 text-blue-800' :
                      p.status === 'Lunas' ? 'bg-emerald-100 text-emerald-800' :
                      p.status === 'Ditolak' ? 'bg-red-100 text-red-700' : 'bg-amber-100 text-amber-800'
                    }`}>
                      {p.status}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-center">
                    <select
                      value={p.kolektibilitas}
                      onChange={(e) => handleUbahKol(p.id, e.target.value)}
                      disabled={p.status !== 'Aktif'}
                      className="px-2 py-1 rounded-lg border border-slate-300 text-xs bg-white disabled:bg-slate-100"
                    >
                      <option value={1}>1 - Lancar</option>
                      <option value={2}>2 - DPK</option>
                      <option value={3}>3 - Kurang Lancar</option>
                      <option value={4}>4 - Diragukan</option>
                      <option value={5}>5 - Macet</option>
                    </select>
                  </td>
                  <td className="px-4 py-3 text-center whitespace-nowrap">
                    {p.status === 'Menunggu' && (
                      <div className="inline-flex gap-1.5">
                        <button
                          onClick={() => handleAksiStatus(p.id, 'setujui')}
                          className="px-2.5 py-1.5 rounded-lg bg-emerald-700 text-white text-xs font-semibold hover:bg-emerald-800 inline-flex items-center gap-1 cursor-pointer"
                        >
                          <Check className="w-3.5 h-3.5" /> Setujui
                        </button>
                        <button
                          onClick={() => handleAksiStatus(p.id, 'tolak')}
                          className="px-2.5 py-1.5 rounded-lg bg-red-600 text-white text-xs font-semibold hover:bg-red-700 inline-flex items-center gap-1 cursor-pointer"
                        >
                          <X className="w-3.5 h-3.5" /> Tolak
                        </button>
                      </div>
                    )}
                    {p.status === 'Aktif' && (
                      <button
                        onClick={() => bukaModalBayar(p)}
                        className="px-3 py-1.5 rounded-lg bg-blue-700 text-white text-xs font-semibold hover:bg-blue-800 inline-flex items-center gap-1 cursor-pointer"
                      >
                        <CreditCard className="w-3.5 h-3.5" /> Bayar Angsuran
                      </button>
                    )}
                    {p.status === 'Lunas' && <span className="text-xs text-emerald-700 font-semibold">Selesai</span>}
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Modal Input Angsuran */}
      {bayarTarget && (
        <div className="fixed inset-0 z-50 bg-black/50 flex items-center justify-center p-4">
          <div className="bg-white rounded-2xl max-w-md w-full p-6 shadow-xl">
            <h3 className="text-lg font-bold text-slate-900 mb-1">Catat Pembayaran Angsuran</h3>
            <p className="text-xs text-slate-500 mb-4">
              {bayarTarget.noPinjaman} • {bayarTarget.namaAnggota} (Sisa Pokok: <strong>{formatRupiah(bayarTarget.sisaPokok)}</strong>)
            </p>
            <form onSubmit={handleSubmitBayar} className="space-y-3">
              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">Bayar Pokok (Rp)</label>
                <input
                  type="number"
                  min="0"
                  max={bayarTarget.sisaPokok}
                  value={formBayar.bayarPokok}
                  onChange={(e) => setFormBayar({ ...formBayar, bayarPokok: e.target.value })}
                  className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                  required
                />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Bayar Bunga / Jasa (Rp)</label>
                  <input
                    type="number"
                    min="0"
                    value={formBayar.bayarBunga}
                    onChange={(e) => setFormBayar({ ...formBayar, bayarBunga: e.target.value })}
                    className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                    required
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-600 mb-1">Denda (Rp)</label>
                  <input
                    type="number"
                    min="0"
                    value={formBayar.bayarDenda}
                    onChange={(e) => setFormBayar({ ...formBayar, bayarDenda: e.target.value })}
                    className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                  />
                </div>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">Keterangan</label>
                <input
                  type="text"
                  value={formBayar.keterangan}
                  onChange={(e) => setFormBayar({ ...formBayar, keterangan: e.target.value })}
                  className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
                />
              </div>
              <div className="p-3 rounded-xl bg-emerald-50 text-emerald-900 text-sm flex justify-between font-bold">
                <span>Total Dibayar:</span>
                <span>{formatRupiah(Number(formBayar.bayarPokok) + Number(formBayar.bayarBunga) + Number(formBayar.bayarDenda))}</span>
              </div>
              <div className="flex justify-end gap-2 pt-2">
                <button type="button" onClick={() => setBayarTarget(null)} className="px-4 py-2 rounded-xl border text-sm cursor-pointer">
                  Batal
                </button>
                <button type="submit" disabled={saving} className="px-4 py-2 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 cursor-pointer disabled:opacity-50">
                  {saving ? 'Menyimpan...' : 'Simpan Kwitansi'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

// ============================================================================
// 2. TAB INDEKS SAHAM & PEMBAGIAN SHU TAHUNAN
// ============================================================================
export function TabShu({ showNotif }) {
  const [tahun, setTahun] = useState(2026);
  const [formShu, setFormShu] = useState({ tahunBuku: 2026, totalShuJasaModal: 10000000, totalShuJasaUsaha: 10000000 });
  const [daftarShu, setDaftarShu] = useState([]);
  const [loading, setLoading] = useState(false);

  const loadShu = async (th = tahun) => {
    try {
      const res = await api.get('/shu', { params: th ? { tahunBuku: th } : {} });
      setDaftarShu(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    loadShu(tahun);
  }, [tahun]);

  const handleHitung = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.post('/shu/hitung', {
        tahunBuku: Number(formShu.tahunBuku),
        totalShuJasaModal: Number(formShu.totalShuJasaModal),
        totalShuJasaUsaha: Number(formShu.totalShuJasaUsaha),
      });
      showNotif('sukses', res.data.pesan);
      setTahun(Number(formShu.tahunBuku));
      loadShu(Number(formShu.tahunBuku));
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal menghitung SHU.');
    } finally {
      setLoading(false);
    }
  };

  const handleBagikan = async () => {
    try {
      const res = await api.put(`/shu/${tahun}/bagikan`);
      showNotif('sukses', res.data.pesan);
      loadShu(tahun);
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal menandai SHU dibagikan.');
    }
  };

  const adaDraft = daftarShu.some((s) => s.status === 'Dihitung');

  return (
    <div className="space-y-6">
      <div className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm">
        <div className="flex items-center gap-2 mb-4">
          <Calculator className="w-5 h-5 text-emerald-700" />
          <h2 className="text-lg font-bold text-slate-900">Hitung Indeks Saham & SHU Tahunan</h2>
        </div>
        <form onSubmit={handleHitung} className="grid md:grid-cols-4 gap-4 items-end">
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">Tahun Buku</label>
            <input
              type="number"
              value={formShu.tahunBuku}
              onChange={(e) => setFormShu({ ...formShu, tahunBuku: e.target.value })}
              className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">Alokasi SHU Jasa Modal (Rp)</label>
            <input
              type="number"
              value={formShu.totalShuJasaModal}
              onChange={(e) => setFormShu({ ...formShu, totalShuJasaModal: e.target.value })}
              className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">Alokasi SHU Jasa Usaha (Rp)</label>
            <input
              type="number"
              value={formShu.totalShuJasaUsaha}
              onChange={(e) => setFormShu({ ...formShu, totalShuJasaUsaha: e.target.value })}
              className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm"
              required
            />
          </div>
          <button
            type="submit"
            disabled={loading}
            className="py-2.5 px-4 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 cursor-pointer disabled:opacity-50"
          >
            {loading ? 'Menghitung...' : 'Hitung SHU & Indeks Saham'}
          </button>
        </form>
      </div>

      <div className="bg-white rounded-2xl border border-slate-200 overflow-hidden shadow-sm">
        <div className="p-4 border-b border-slate-100 flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <span className="font-bold text-slate-800">Hasil Pembagian SHU Tahun</span>
            <input
              type="number"
              value={tahun}
              onChange={(e) => setTahun(Number(e.target.value))}
              className="w-24 px-2.5 py-1 rounded-lg border border-slate-300 text-sm font-semibold"
            />
          </div>
          {adaDraft && (
            <button
              onClick={handleBagikan}
              className="px-4 py-2 rounded-xl bg-amber-500 text-slate-950 text-xs font-bold hover:bg-amber-400 cursor-pointer"
            >
              Sahkan & Tandai SHU Dibagikan
            </button>
          )}
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead className="bg-slate-50 text-xs uppercase text-slate-600">
              <tr>
                <th className="px-4 py-3 text-left">Anggota</th>
                <th className="px-4 py-3 text-right">Total Modal (SP+SW)</th>
                <th className="px-4 py-3 text-center">Indeks Saham</th>
                <th className="px-4 py-3 text-right">SHU Modal</th>
                <th className="px-4 py-3 text-right">SHU Usaha</th>
                <th className="px-4 py-3 text-right">Total SHU</th>
                <th className="px-4 py-3 text-center">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {daftarShu.length === 0 ? (
                <tr><td colSpan={7} className="p-6 text-center text-slate-400">Belum ada data SHU untuk tahun {tahun}.</td></tr>
              ) : (
                daftarShu.map((s) => (
                  <tr key={s.id} className="hover:bg-slate-50/70">
                    <td className="px-4 py-3">
                      <div className="font-bold text-slate-800">{s.namaAnggota}</div>
                      <div className="text-xs font-mono text-slate-400">{s.noAnggota}</div>
                    </td>
                    <td className="px-4 py-3 text-right">{formatRupiah(s.totalSimpananModal)}</td>
                    <td className="px-4 py-3 text-center">
                      <span className="px-2.5 py-0.5 rounded-full bg-amber-100 text-amber-800 text-xs font-bold">
                        {s.indeksSahamPersen}%
                      </span>
                    </td>
                    <td className="px-4 py-3 text-right">{formatRupiah(s.shuJasaModal)}</td>
                    <td className="px-4 py-3 text-right">{formatRupiah(s.shuJasaUsaha)}</td>
                    <td className="px-4 py-3 text-right font-bold text-emerald-700">{formatRupiah(s.totalShuDiterima)}</td>
                    <td className="px-4 py-3 text-center">
                      <span className={`px-2.5 py-0.5 rounded-full text-xs font-semibold ${
                        s.status === 'Dibagikan' ? 'bg-emerald-100 text-emerald-800' : 'bg-slate-100 text-slate-700'
                      }`}>{s.status}</span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

// ============================================================================
// 3. TAB PELAPORAN (PREVIEW JSON + CETAK PDF + EXPORT EXCEL .xlsx)
// ============================================================================
export function TabLaporan({ showNotif }) {
  const [jenis, setJenis] = useState('anggota'); // 'anggota' | 'simpanan' | 'pinjaman'
  const [filters, setFilters] = useState({
    search: '', status: '', kategori: '', jenisTransaksi: '', kolektibilitas: '', dariTanggal: '', sampaiTanggal: '',
  });
  const [preview, setPreview] = useState(null);
  const [loading, setLoading] = useState(false);
  const [downloading, setDownloading] = useState('');

  const buildParams = () => {
    const p = {};
    if (jenis === 'anggota') {
      if (filters.search) p.search = filters.search;
      if (filters.status) p.status = filters.status;
      if (filters.dariTanggal) p.dariTanggal = filters.dariTanggal;
      if (filters.sampaiTanggal) p.sampaiTanggal = filters.sampaiTanggal;
    } else if (jenis === 'simpanan') {
      if (filters.kategori) p.kategori = filters.kategori;
      if (filters.jenisTransaksi) p.jenisTransaksi = filters.jenisTransaksi;
      if (filters.dariTanggal) p.dariTanggal = filters.dariTanggal;
      if (filters.sampaiTanggal) p.sampaiTanggal = filters.sampaiTanggal;
    } else {
      if (filters.status) p.status = filters.status;
      if (filters.kolektibilitas) p.kolektibilitas = filters.kolektibilitas;
    }
    return p;
  };

  const loadPreview = async () => {
    setLoading(true);
    try {
      const res = await api.get(`/laporan/${jenis}`, { params: buildParams() });
      setPreview(res.data);
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal memuat preview laporan.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setPreview(null);
    loadPreview();
  }, [jenis]);

  const handleDownload = async (format) => {
    setDownloading(format);
    try {
      const res = await api.get(`/laporan/${jenis}/${format}`, {
        params: buildParams(),
        responseType: 'blob',
      });

      if (format === 'pdf') {
        const blobUrl = URL.createObjectURL(new Blob([res.data], { type: 'application/pdf' }));
        window.open(blobUrl, '_blank');
        setTimeout(() => URL.revokeObjectURL(blobUrl), 30000);
      } else {
        const blobUrl = URL.createObjectURL(res.data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = `laporan_${jenis}_${new Date().toISOString().slice(0, 10)}.xlsx`;
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(blobUrl);
      }
      showNotif('sukses', `Berhasil mengekspor laporan ${jenis} (${format.toUpperCase()})!`);
    } catch (err) {
      showNotif('error', `Gagal mengunduh ${format.toUpperCase()}. Pastikan backend sedang berjalan.`);
    } finally {
      setDownloading('');
    }
  };

  return (
    <div className="space-y-5">
      <div className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="text-lg font-bold text-slate-900">Pusat Laporan Koperasi (PDF & Excel)</h2>
            <p className="text-xs text-slate-500">Digenerate langsung oleh QuestPDF & ClosedXML dari ASP.NET Core.</p>
          </div>
          <div className="flex gap-2">
            <button
              onClick={() => handleDownload('pdf')}
              disabled={!!downloading}
              className="px-4 py-2 rounded-xl bg-red-600 text-white text-xs font-bold hover:bg-red-700 inline-flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
            >
              <FileText className="w-4 h-4" />
              {downloading === 'pdf' ? 'Menyiapkan PDF...' : 'Cetak PDF'}
            </button>
            <button
              onClick={() => handleDownload('excel')}
              disabled={!!downloading}
              className="px-4 py-2 rounded-xl bg-emerald-700 text-white text-xs font-bold hover:bg-emerald-800 inline-flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
            >
              <FileSpreadsheet className="w-4 h-4" />
              {downloading === 'excel' ? 'Menyiapkan Excel...' : 'Export Excel (.xlsx)'}
            </button>
          </div>
        </div>

        {/* Pilihan Jenis Laporan */}
        <div className="flex flex-wrap gap-2">
          {[
            { id: 'anggota', label: '1. Daftar Anggota' },
            { id: 'simpanan', label: '2. Mutasi Simpanan' },
            { id: 'pinjaman', label: '3. Pinjaman & Kolektibilitas' },
          ].map((item) => (
            <button
              key={item.id}
              onClick={() => setJenis(item.id)}
              className={`px-3.5 py-2 rounded-xl text-xs font-semibold cursor-pointer ${
                jenis === item.id ? 'bg-slate-900 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
              }`}
            >
              {item.label}
            </button>
          ))}
        </div>

        {/* Filter dinamis sesuai jenis laporan */}
        <div className="grid grid-cols-1 md:grid-cols-5 gap-3 pt-2 border-t border-slate-100 items-end">
          {jenis === 'anggota' && (
            <>
              <input type="text" placeholder="Cari Nama / NIK / No..." value={filters.search} onChange={(e) => setFilters({ ...filters, search: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs" />
              <select value={filters.status} onChange={(e) => setFilters({ ...filters, status: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs bg-white">
                <option value="">Semua Status</option>
                <option value="Aktif">Aktif</option>
                <option value="Menunggu">Menunggu</option>
                <option value="Keluar">Keluar</option>
              </select>
              <input type="date" value={filters.dariTanggal} onChange={(e) => setFilters({ ...filters, dariTanggal: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs" />
              <input type="date" value={filters.sampaiTanggal} onChange={(e) => setFilters({ ...filters, sampaiTanggal: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs" />
            </>
          )}

          {jenis === 'simpanan' && (
            <>
              <select value={filters.kategori} onChange={(e) => setFilters({ ...filters, kategori: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs bg-white">
                <option value="">Semua Kategori</option>
                <option value="Anggota">Simpanan Anggota</option>
                <option value="Umum">Simpanan Umum</option>
              </select>
              <select value={filters.jenisTransaksi} onChange={(e) => setFilters({ ...filters, jenisTransaksi: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs bg-white">
                <option value="">Semua Jenis</option>
                <option value="Setor">Setor</option>
                <option value="Tarik">Tarik</option>
                <option value="Bunga">Bunga</option>
              </select>
              <input type="date" value={filters.dariTanggal} onChange={(e) => setFilters({ ...filters, dariTanggal: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs" />
              <input type="date" value={filters.sampaiTanggal} onChange={(e) => setFilters({ ...filters, sampaiTanggal: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs" />
            </>
          )}

          {jenis === 'pinjaman' && (
            <>
              <select value={filters.status} onChange={(e) => setFilters({ ...filters, status: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs bg-white">
                <option value="">Semua Status</option>
                <option value="Menunggu">Menunggu</option>
                <option value="Aktif">Aktif</option>
                <option value="Lunas">Lunas</option>
                <option value="Ditolak">Ditolak</option>
              </select>
              <select value={filters.kolektibilitas} onChange={(e) => setFilters({ ...filters, kolektibilitas: e.target.value })} className="px-3 py-2 rounded-xl border border-slate-300 text-xs bg-white">
                <option value="">Semua Kolektibilitas</option>
                <option value="1">1 - Lancar</option>
                <option value="2">2 - DPK</option>
                <option value="3">3 - Kurang Lancar</option>
                <option value="4">4 - Diragukan</option>
                <option value="5">5 - Macet</option>
              </select>
            </>
          )}

          <button
            onClick={loadPreview}
            className="px-4 py-2 rounded-xl bg-slate-800 text-white text-xs font-semibold hover:bg-slate-900 cursor-pointer"
          >
            Tampilkan Preview
          </button>
        </div>
      </div>

      {/* Tabel Preview */}
      <div className="bg-white rounded-2xl border border-slate-200 overflow-x-auto shadow-sm">
        {loading ? (
          <div className="p-8 text-center text-sm text-slate-400">Memuat preview laporan...</div>
        ) : !preview || preview.data?.length === 0 ? (
          <div className="p-8 text-center text-sm text-slate-400">Tidak ada data untuk filter ini.</div>
        ) : (
          <table className="w-full text-xs">
            <thead className="bg-slate-50 uppercase text-slate-600">
              {jenis === 'anggota' && (
                <tr>
                  <th className="px-3 py-3 text-left">No. Anggota</th>
                  <th className="px-3 py-3 text-left">NIK</th>
                  <th className="px-3 py-3 text-left">Nama</th>
                  <th className="px-3 py-3 text-center">Status</th>
                  <th className="px-3 py-3 text-right">Simp. Modal</th>
                  <th className="px-3 py-3 text-right">Simp. Umum</th>
                  <th className="px-3 py-3 text-center">Tgl Gabung</th>
                </tr>
              )}
              {jenis === 'simpanan' && (
                <tr>
                  <th className="px-3 py-3 text-left">Tanggal</th>
                  <th className="px-3 py-3 text-left">Kode</th>
                  <th className="px-3 py-3 text-left">Anggota & Produk</th>
                  <th className="px-3 py-3 text-center">Jenis</th>
                  <th className="px-3 py-3 text-right">Nominal</th>
                  <th className="px-3 py-3 text-right">Saldo Akhir</th>
                </tr>
              )}
              {jenis === 'pinjaman' && (
                <tr>
                  <th className="px-3 py-3 text-left">No. Pinjaman</th>
                  <th className="px-3 py-3 text-left">Anggota</th>
                  <th className="px-3 py-3 text-left">Produk</th>
                  <th className="px-3 py-3 text-right">Plafon</th>
                  <th className="px-3 py-3 text-right">Sisa Pokok</th>
                  <th className="px-3 py-3 text-center">Status / Kol.</th>
                </tr>
              )}
            </thead>
            <tbody className="divide-y divide-slate-100">
              {jenis === 'anggota' && preview.data.map((r) => (
                <tr key={r.id}>
                  <td className="px-3 py-2.5 font-mono">{r.noAnggota}</td>
                  <td className="px-3 py-2.5">{r.nik}</td>
                  <td className="px-3 py-2.5 font-semibold">{r.namaLengkap}</td>
                  <td className="px-3 py-2.5 text-center">{r.status}</td>
                  <td className="px-3 py-2.5 text-right">{formatRupiah(r.simpananModal)}</td>
                  <td className="px-3 py-2.5 text-right">{formatRupiah(r.simpananUmum)}</td>
                  <td className="px-3 py-2.5 text-center">{formatTanggal(r.tanggalGabung)}</td>
                </tr>
              ))}
              {jenis === 'simpanan' && preview.data.map((r, i) => (
                <tr key={i}>
                  <td className="px-3 py-2.5">{formatTanggal(r.tanggalTransaksi)}</td>
                  <td className="px-3 py-2.5 font-mono">{r.kodeTransaksi}</td>
                  <td className="px-3 py-2.5"><strong>{r.namaAnggota}</strong> ({r.namaProduk})</td>
                  <td className="px-3 py-2.5 text-center font-semibold">{r.jenisTransaksi}</td>
                  <td className="px-3 py-2.5 text-right">{formatRupiah(r.nominal)}</td>
                  <td className="px-3 py-2.5 text-right">{formatRupiah(r.saldoSesudah)}</td>
                </tr>
              ))}
              {jenis === 'pinjaman' && preview.data.map((r, i) => (
                <tr key={i}>
                  <td className="px-3 py-2.5 font-mono">{r.noPinjaman}</td>
                  <td className="px-3 py-2.5 font-semibold">{r.namaAnggota}</td>
                  <td className="px-3 py-2.5">{r.namaProduk}</td>
                  <td className="px-3 py-2.5 text-right">{formatRupiah(r.jumlahPokok)}</td>
                  <td className="px-3 py-2.5 text-right font-semibold">{formatRupiah(r.sisaPokok)}</td>
                  <td className="px-3 py-2.5 text-center">{r.status} (Kol {r.kolektibilitas})</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}

// ============================================================================
// 4. TAB EDIT COMPANY PROFILE (CMS HALAMAN PUBLIK)
// ============================================================================
export function TabProfil({ showNotif }) {
  const [form, setForm] = useState(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.get('/publik/profil').then((res) => setForm(res.data));
  }, []);

  const handleSave = async (e) => {
    e.preventDefault();
    setSaving(true);
    try {
      const res = await api.put('/admin/profil', {
        namaKoperasi: form.namaKoperasi,
        tagline: form.tagline,
        tentangKami: form.tentangKami,
        alamat: form.alamat,
        noTelepon: form.noTelepon,
        email: form.email,
        jamOperasional: form.jamOperasional,
      });
      showNotif('sukses', `${res.data.pesan} Cek Halaman Publik (/) untuk melihat perubahannya.`);
    } catch (err) {
      showNotif('error', err.response?.data?.pesan || 'Gagal memperbarui profil.');
    } finally {
      setSaving(false);
    }
  };

  if (!form) return <div className="text-sm text-slate-400">Memuat profil koperasi...</div>;

  return (
    <div className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm max-w-2xl">
      <h2 className="text-lg font-bold text-slate-900 mb-1">Pengaturan Company Profile (Halaman Publik)</h2>
      <p className="text-xs text-slate-500 mb-5">Perubahan di sini langsung tampil di Landing Page publik & kop laporan PDF/Excel.</p>
      <form onSubmit={handleSave} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Nama Koperasi</label>
          <input type="text" value={form.namaKoperasi} onChange={(e) => setForm({ ...form, namaKoperasi: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Tagline Hero</label>
          <input type="text" value={form.tagline} onChange={(e) => setForm({ ...form, tagline: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Tentang Kami</label>
          <textarea rows={3} value={form.tentangKami} onChange={(e) => setForm({ ...form, tentangKami: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
        </div>
        <div className="grid md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">No. Telepon</label>
            <input type="text" value={form.noTelepon} onChange={(e) => setForm({ ...form, noTelepon: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">Email Resmi</label>
            <input type="email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
          </div>
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Alamat Kantor</label>
          <input type="text" value={form.alamat} onChange={(e) => setForm({ ...form, alamat: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Jam Operasional</label>
          <input type="text" value={form.jamOperasional} onChange={(e) => setForm({ ...form, jamOperasional: e.target.value })} className="w-full px-3 py-2 rounded-xl border border-slate-300 text-sm" required />
        </div>
        <button type="submit" disabled={saving} className="px-5 py-2.5 rounded-xl bg-emerald-700 text-white text-sm font-semibold hover:bg-emerald-800 inline-flex items-center gap-2 cursor-pointer disabled:opacity-50">
          <Save className="w-4 h-4" /> {saving ? 'Menyimpan...' : 'Simpan Perubahan'}
        </button>
      </form>
    </div>
  );
}