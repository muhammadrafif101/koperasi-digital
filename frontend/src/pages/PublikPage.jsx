import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Building2, Calculator, ShieldCheck, Wallet, Landmark, ArrowRight, Phone, Mail, MapPin, Clock } from 'lucide-react';
import api, { formatRupiah } from '../services/api';
import { useAuth } from '../context/AuthContext';

export default function PublikPage() {
  const { user } = useAuth();
  const [profil, setProfil] = useState(null);
  const [produk, setProduk] = useState({ simpananAnggota: [], simpananUmum: [], produkPinjaman: [] });
  const [tabProduk, setTabProduk] = useState('umum');
  const [loading, setLoading] = useState(true);

  const [simForm, setSimForm] = useState({ produkPinjamanId: 1, jumlahPokok: 10000000, tenorBulan: 12 });
  const [hasilSimulasi, setHasilSimulasi] = useState(null);
  const [errorSimulasi, setErrorSimulasi] = useState('');
  const [loadingSim, setLoadingSim] = useState(false);

  useEffect(() => {
    async function loadPublik() {
      try {
        const [resProfil, resProduk] = await Promise.all([
          api.get('/publik/profil'),
          api.get('/publik/produk'),
        ]);
        setProfil(resProfil.data);
        setProduk(resProduk.data);
        if (resProduk.data.produkPinjaman?.length > 0) {
          setSimForm((prev) => ({ ...prev, produkPinjamanId: resProduk.data.produkPinjaman[0].id }));
        }
      } catch (err) {
        console.error('Gagal memuat data publik:', err);
      } finally {
        setLoading(false);
      }
    }
    loadPublik();
  }, []);

  const handleSimulasi = async (e) => {
    e.preventDefault();
    setErrorSimulasi('');
    setHasilSimulasi(null);
    setLoadingSim(true);
    try {
      const res = await api.post('/publik/simulasi-pinjaman', {
        produkPinjamanId: Number(simForm.produkPinjamanId),
        jumlahPokok: Number(simForm.jumlahPokok),
        tenorBulan: Number(simForm.tenorBulan),
      });
      setHasilSimulasi(res.data);
    } catch (err) {
      setErrorSimulasi(err.response?.data?.pesan || 'Gagal menghitung simulasi. Periksa input Anda.');
    } finally {
      setLoadingSim(false);
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 text-slate-600">
        Memuat portal koperasi...
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-800">
      {/* Navbar */}
      <header className="sticky top-0 z-30 bg-white/90 backdrop-blur border-b border-slate-200">
        <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between">
          <div className="flex items-center gap-2.5 font-bold text-emerald-800 text-lg">
            <Building2 className="w-6 h-6 text-emerald-600" />
            <span>{profil?.namaKoperasi || 'Koperasi Digital'}</span>
          </div>

          <nav className="hidden md:flex items-center gap-6 text-sm font-medium text-slate-600">
            <a href="#produk" className="hover:text-emerald-700">Produk & Layanan</a>
            <a href="#simulasi" className="hover:text-emerald-700">Simulasi Pinjaman</a>
            <a href="#kontak" className="hover:text-emerald-700">Kontak</a>
          </nav>

          <div className="flex items-center gap-2">
            {user ? (
              <Link
                to={user.peran === 'Anggota' ? '/portal' : '/admin'}
                className="px-4 py-2 rounded-lg bg-emerald-700 text-white text-sm font-medium hover:bg-emerald-800 flex items-center gap-1.5"
              >
                Buka {user.peran === 'Anggota' ? 'Portal Anggota' : 'Admin Dashboard'}
                <ArrowRight className="w-4 h-4" />
              </Link>
            ) : (
              <>
                <Link to="/auth" className="px-4 py-2 rounded-lg text-sm font-medium text-emerald-700 hover:bg-emerald-50">
                  Masuk
                </Link>
                <Link to="/auth?tab=register" className="px-4 py-2 rounded-lg bg-emerald-700 text-white text-sm font-medium hover:bg-emerald-800">
                  Daftar Anggota
                </Link>
              </>
            )}
          </div>
        </div>
      </header>

      {/* Hero Section */}
      <section className="bg-gradient-to-br from-emerald-900 via-emerald-800 to-teal-900 text-white py-20 px-4">
        <div className="max-w-6xl mx-auto grid md:grid-cols-2 gap-10 items-center">
          <div>
            <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-white/10 text-emerald-200 text-xs font-medium mb-4">
              <ShieldCheck className="w-4 h-4" /> Sistem Koperasi Digital Terintegrasi
            </span>
            <h1 className="text-3xl md:text-5xl font-bold leading-tight mb-4">
              {profil?.tagline}
            </h1>
            <p className="text-emerald-100/90 text-base leading-relaxed mb-8">
              {profil?.tentangKami}
            </p>
            <div className="flex flex-wrap gap-3">
              <Link
                to="/auth?tab=register"
                className="px-6 py-3 rounded-xl bg-amber-400 text-slate-900 font-semibold hover:bg-amber-300 transition flex items-center gap-2"
              >
                Gabung Jadi Anggota <ArrowRight className="w-4 h-4" />
              </Link>
              <a
                href="#simulasi"
                className="px-6 py-3 rounded-xl bg-white/10 text-white font-medium hover:bg-white/20 transition"
              >
                Hitung Simulasi Pinjaman
              </a>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="bg-white/10 backdrop-blur rounded-2xl p-5 border border-white/15">
              <Wallet className="w-7 h-7 text-amber-300 mb-3" />
              <h3 className="font-semibold text-lg">Simpanan Berbunga</h3>
              <p className="text-xs text-emerald-100/80 mt-1">Bunga hingga 3,60% per tahun & bebas biaya admin.</p>
            </div>
            <div className="bg-white/10 backdrop-blur rounded-2xl p-5 border border-white/15">
              <Landmark className="w-7 h-7 text-amber-300 mb-3" />
              <h3 className="font-semibold text-lg">Pembiayaan Adil</h3>
              <p className="text-xs text-emerald-100/80 mt-1">Pilihan bunga flat maupun menurun sesuai kebutuhan.</p>
            </div>
            <div className="col-span-2 bg-white/10 backdrop-blur rounded-2xl p-5 border border-white/15">
              <h3 className="font-semibold text-lg text-amber-300">Transparansi Indeks Saham & SHU</h3>
              <p className="text-xs text-emerald-100/80 mt-1">
                Anggota resmi berhak atas pembagian Sisa Hasil Usaha (SHU) tahunan berdasarkan kontribusi modal & transaksi, dapat dipantau langsung lewat Portal Anggota.
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* Katalog Produk */}
      <section id="produk" className="max-w-6xl mx-auto px-4 py-16">
        <div className="text-center mb-10">
          <h2 className="text-2xl md:text-3xl font-bold text-slate-900">Produk & Layanan Kami</h2>
          <p className="text-slate-500 mt-2 text-sm">Data produk ditarik langsung secara real-time dari PostgreSQL via ASP.NET Core API.</p>

          <div className="inline-flex mt-6 p-1 bg-slate-200/70 rounded-xl">
            {[
              { id: 'umum', label: 'Simpanan Umum' },
              { id: 'anggota', label: 'Simpanan Anggota (Modal)' },
              { id: 'pinjaman', label: 'Produk Pinjaman' },
            ].map((t) => (
              <button
                key={t.id}
                onClick={() => setTabProduk(t.id)}
                className={`px-4 py-2 rounded-lg text-sm font-medium transition cursor-pointer ${
                  tabProduk === t.id ? 'bg-white text-emerald-800 shadow-sm' : 'text-slate-600 hover:text-slate-900'
                }`}
              >
                {t.label}
              </button>
            ))}
          </div>
        </div>

        <div className="grid md:grid-cols-3 gap-6">
          {tabProduk === 'umum' && produk.simpananUmum.map((p) => (
            <div key={p.id} className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm">
              <div className="flex justify-between items-start mb-3">
                <span className="px-2.5 py-1 rounded-md bg-emerald-50 text-emerald-700 text-xs font-bold">{p.kode}</span>
                <span className="text-sm font-bold text-emerald-700">{p.bungaPersen}% / thn</span>
              </div>
              <h3 className="text-lg font-bold text-slate-900">{p.nama}</h3>
              <p className="text-sm text-slate-500 mt-2 mb-4">{p.deskripsi}</p>
              <div className="text-xs text-slate-600 space-y-1 border-t pt-3">
                <div>Saldo Minimum: <span className="font-semibold">{formatRupiah(p.saldoMinimum)}</span></div>
                <div>Biaya Admin: <span className="font-semibold">{formatRupiah(p.biayaAdmin)}</span></div>
                <div>Penarikan: <span className="font-semibold">{p.bisaDitarik ? 'Fleksibel' : 'Sesuai Jadwal'}</span></div>
              </div>
            </div>
          ))}

          {tabProduk === 'anggota' && produk.simpananAnggota.map((p) => (
            <div key={p.id} className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm">
              <div className="flex justify-between items-start mb-3">
                <span className="px-2.5 py-1 rounded-md bg-amber-50 text-amber-800 text-xs font-bold">{p.kode}</span>
                <span className="text-xs font-semibold px-2.5 py-1 rounded-full bg-slate-100 text-slate-700">Modal / Indeks Saham</span>
              </div>
              <h3 className="text-lg font-bold text-slate-900">{p.nama}</h3>
              <p className="text-sm text-slate-500 mt-2 mb-4">{p.deskripsi}</p>
              <div className="text-xs text-slate-600 space-y-1 border-t pt-3">
                <div>Nominal Ketentuan: <span className="font-semibold text-emerald-700">{formatRupiah(p.nominalWajib)}</span></div>
                <div>Hak SHU: <span className="font-semibold">Diperhitungkan dalam Jasa Modal</span></div>
              </div>
            </div>
          ))}

          {tabProduk === 'pinjaman' && produk.produkPinjaman.map((p) => (
            <div key={p.id} className="bg-white rounded-2xl p-6 border border-slate-200 shadow-sm">
              <div className="flex justify-between items-start mb-3">
                <span className="px-2.5 py-1 rounded-md bg-blue-50 text-blue-700 text-xs font-bold">{p.kode}</span>
                <span className="text-sm font-bold text-blue-700">{p.bungaPersen}% / bln ({p.tipeBunga})</span>
              </div>
              <h3 className="text-lg font-bold text-slate-900">{p.nama}</h3>
              <p className="text-sm text-slate-500 mt-2 mb-4">{p.deskripsi}</p>
              <div className="text-xs text-slate-600 space-y-1 border-t pt-3">
                <div>Plafon: <span className="font-semibold">{formatRupiah(p.plafonMin)} – {formatRupiah(p.plafonMax)}</span></div>
                <div>Tenor Maksimal: <span className="font-semibold">{p.tenorMaxBulan} bulan</span></div>
              </div>
            </div>
          ))}
        </div>
      </section>

      {/* Kalkulator Simulasi Pinjaman */}
      <section id="simulasi" className="bg-white border-y border-slate-200 py-16 px-4">
        <div className="max-w-4xl mx-auto">
          <div className="flex items-center gap-3 mb-6">
            <div className="p-3 rounded-xl bg-emerald-100 text-emerald-700">
              <Calculator className="w-6 h-6" />
            </div>
            <div>
              <h2 className="text-2xl font-bold text-slate-900">Kalkulator Simulasi Pinjaman</h2>
              <p className="text-sm text-slate-500">Dihitung langsung oleh backend ASP.NET Core (mendukung bunga Flat & Menurun).</p>
            </div>
          </div>

          <div className="grid md:grid-cols-2 gap-8 items-start">
            <form onSubmit={handleSimulasi} className="space-y-4 bg-slate-50 p-6 rounded-2xl border border-slate-200">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-1">Pilih Produk Pinjaman</label>
                <select
                  value={simForm.produkPinjamanId}
                  onChange={(e) => setSimForm({ ...simForm, produkPinjamanId: e.target.value })}
                  className="w-full px-3 py-2.5 rounded-xl border border-slate-300 bg-white text-sm"
                >
                  {produk.produkPinjaman.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.nama} — {p.bungaPersen}%/bln ({p.tipeBunga})
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-1">Jumlah Pinjaman (Rp)</label>
                <input
                  type="number"
                  min="500000"
                  step="500000"
                  value={simForm.jumlahPokok}
                  onChange={(e) => setSimForm({ ...simForm, jumlahPokok: e.target.value })}
                  className="w-full px-3 py-2.5 rounded-xl border border-slate-300 bg-white text-sm"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-1">Tenor (Bulan)</label>
                <input
                  type="number"
                  min="1"
                  max="60"
                  value={simForm.tenorBulan}
                  onChange={(e) => setSimForm({ ...simForm, tenorBulan: e.target.value })}
                  className="w-full px-3 py-2.5 rounded-xl border border-slate-300 bg-white text-sm"
                  required
                />
              </div>

              {errorSimulasi && (
                <div className="p-3 rounded-xl bg-red-50 border border-red-200 text-red-700 text-xs">
                  {errorSimulasi}
                </div>
              )}

              <button
                type="submit"
                disabled={loadingSim}
                className="w-full py-3 rounded-xl bg-emerald-700 text-white font-semibold hover:bg-emerald-800 transition cursor-pointer disabled:opacity-50"
              >
                {loadingSim ? 'Menghitung...' : 'Hitung Estimasi Angsuran'}
              </button>
            </form>

            <div className="bg-emerald-950 text-white p-6 rounded-2xl min-h-[260px] flex flex-col justify-center">
              {!hasilSimulasi ? (
                <p className="text-emerald-200/80 text-sm text-center">
                  Masukkan nominal & tenor di samping lalu klik <strong>Hitung Estimasi Angsuran</strong> untuk melihat rinciannya.
                </p>
              ) : (
                <div className="space-y-3">
                  <div className="text-xs uppercase tracking-wider text-amber-300 font-semibold">
                    {hasilSimulasi.namaProduk} • Bunga {hasilSimulasi.tipeBunga} ({hasilSimulasi.bungaPersenPerBulan}%/bln)
                  </div>

                  {hasilSimulasi.tipeBunga === 'Flat' ? (
                    <div>
                      <div className="text-xs text-emerald-200">Estimasi Angsuran per Bulan</div>
                      <div className="text-3xl font-bold text-white">{formatRupiah(hasilSimulasi.totalAngsuranPerBulan)}</div>
                      <div className="text-xs text-emerald-200/80 mt-1">
                        Pokok {formatRupiah(hasilSimulasi.angsuranPokokPerBulan)} + Bunga {formatRupiah(hasilSimulasi.angsuranBungaPerBulan)}
                      </div>
                    </div>
                  ) : (
                    <div>
                      <div className="text-xs text-emerald-200">Angsuran Bulan Pertama → Bulan Terakhir</div>
                      <div className="text-2xl font-bold text-white">
                        {formatRupiah(hasilSimulasi.angsuranBulanPertama)} → {formatRupiah(hasilSimulasi.angsuranBulanTerakhir)}
                      </div>
                      <div className="text-xs text-emerald-200/80 mt-1">
                        Pokok tetap {formatRupiah(hasilSimulasi.angsuranPokokPerBulan)}/bln, bunga menurun tiap bulan.
                      </div>
                    </div>
                  )}

                  <div className="border-t border-white/15 pt-3 grid grid-cols-2 gap-3 text-xs">
                    <div>
                      <span className="text-emerald-200/80 block">Total Bunga</span>
                      <span className="font-semibold text-base">{formatRupiah(hasilSimulasi.totalBunga)}</span>
                    </div>
                    <div>
                      <span className="text-emerald-200/80 block">Total Pengembalian</span>
                      <span className="font-semibold text-base text-amber-300">{formatRupiah(hasilSimulasi.totalBayar)}</span>
                    </div>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      </section>

      {/* Footer Kontak */}
      <footer id="kontak" className="bg-slate-900 text-slate-300 py-12 px-4">
        <div className="max-w-6xl mx-auto grid md:grid-cols-2 gap-8 text-sm">
          <div>
            <h3 className="text-white font-bold text-lg mb-2">{profil?.namaKoperasi}</h3>
            <p className="text-slate-400 max-w-md">{profil?.tentangKami}</p>
          </div>
          <div className="space-y-2">
            <div className="flex items-center gap-2"><MapPin className="w-4 h-4 text-emerald-400" /> {profil?.alamat}</div>
            <div className="flex items-center gap-2"><Phone className="w-4 h-4 text-emerald-400" /> {profil?.noTelepon}</div>
            <div className="flex items-center gap-2"><Mail className="w-4 h-4 text-emerald-400" /> {profil?.email}</div>
            <div className="flex items-center gap-2"><Clock className="w-4 h-4 text-emerald-400" /> {profil?.jamOperasional}</div>
          </div>
        </div>
      </footer>
    </div>
  );
}