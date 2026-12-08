export default function AdminFooter() {
  return (
    <footer className="bg-white border-t border-slate-200 px-6 py-3 flex items-center justify-between text-xs text-slate-500">
      <div>
        <strong>KSP Sejahtera Digital &copy; {new Date().getFullYear()}</strong> — ASP.NET Core 8 + React
      </div>
      <div className="hidden sm:block">
        <b>Version:</b> 1.0.0
      </div>
    </footer>
  );
}