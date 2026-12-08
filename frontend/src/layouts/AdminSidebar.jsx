import { useEffect, useState } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import { Building2, Search, X, ChevronRight, ChevronDown } from 'lucide-react';
import { adminSidebarConfig } from '../config/sidebar';
import { useAuth } from '../context/AuthContext';

export default function AdminSidebar({ isOpen, badges = {} }) {
  const { user } = useAuth();
  const location = useLocation();
  const [search, setSearch] = useState('');
  const [openGroups, setOpenGroups] = useState({});

  // Otomatis buka grup parent jika halaman anak sedang aktif!
  useEffect(() => {
    const activeGroups = {};
    adminSidebarConfig.forEach((group) => {
      if (group.children?.some((c) => location.pathname.startsWith(c.path))) {
        activeGroups[group.code] = true;
      }
    });
    setOpenGroups((prev) => ({ ...prev, ...activeGroups }));
  }, [location.pathname]);

  const toggleGroup = (code) => {
    setOpenGroups((prev) => ({ ...prev, [code]: !prev[code] }));
  };

  const keyword = search.trim().toLowerCase();

  // Filter menu sesuai Role user + kata kunci Search
  const visibleMenus = adminSidebarConfig
    .filter((g) => !g.roles || g.roles.includes(user?.peran))
    .map((g) => {
      const allowedChildren = (g.children || []).filter(
        (c) => !c.roles || c.roles.includes(user?.peran)
      );
      if (!keyword) return { ...g, children: allowedChildren };

      const groupMatch = g.label.toLowerCase().includes(keyword);
      const matchedChildren = allowedChildren.filter((c) =>
        c.label.toLowerCase().includes(keyword)
      );
      if (groupMatch || matchedChildren.length > 0) {
        return { ...g, children: groupMatch ? allowedChildren : matchedChildren };
      }
      return null;
    })
    .filter(Boolean);

  if (!isOpen) return null;

  return (
    <aside className="w-64 bg-emerald-950 text-white flex flex-col shrink-0 min-h-screen">
      {/* Brand Logo */}
      <NavLink to="/admin" className="h-14 px-5 border-b border-white/10 flex items-center gap-2.5">
        <Building2 className="w-6 h-6 text-amber-300 shrink-0" />
        <span className="font-bold text-sm tracking-wide">
          <strong>KSP</strong> Sejahtera Digital
        </span>
      </NavLink>

      {/* Sidebar Search Form (gaya sidebar.blade.php lo!) */}
      <div className="p-3 border-b border-white/10">
        <div className="relative">
          <Search className="w-3.5 h-3.5 text-emerald-300/70 absolute left-3 top-2.5" />
          <input
            type="text"
            placeholder="Cari menu..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full pl-8 pr-7 py-1.5 rounded-lg bg-white/10 text-xs text-white placeholder:text-emerald-200/50 focus:outline-none focus:ring-1 focus:ring-amber-300"
          />
          {search && (
            <button
              onClick={() => setSearch('')}
              className="absolute right-2 top-2 text-emerald-200 hover:text-white cursor-pointer"
            >
              <X className="w-3.5 h-3.5" />
            </button>
          )}
        </div>
      </div>

      {/* Daftar Menu Treeview */}
      <nav className="p-3 space-y-1 flex-1 overflow-y-auto">
        {visibleMenus.map((group) => {
          const GroupIcon = group.icon;
          const hasChildren = group.children && group.children.length > 0;
          const isExpanded = keyword ? true : !!openGroups[group.code];

          if (!hasChildren && group.path) {
            return (
              <NavLink
                key={group.code}
                to={group.path}
                end={group.end}
                className={({ isActive }) =>
                  `flex items-center gap-2.5 px-3 py-2.5 rounded-xl text-xs font-semibold transition ${
                    isActive ? 'bg-emerald-700 text-white shadow-sm' : 'text-emerald-100/80 hover:bg-white/10'
                  }`
                }
              >
                <GroupIcon className="w-4 h-4 shrink-0" />
                <span>{group.label}</span>
              </NavLink>
            );
          }

          return (
            <div key={group.code} className="space-y-0.5">
              <button
                onClick={() => toggleGroup(group.code)}
                className="w-full flex items-center justify-between px-3 py-2.5 rounded-xl text-xs font-semibold text-emerald-100/90 hover:bg-white/10 transition cursor-pointer"
              >
                <span className="flex items-center gap-2.5">
                  <GroupIcon className="w-4 h-4 shrink-0 text-amber-300/90" />
                  <span>{group.label}</span>
                </span>
                {isExpanded ? <ChevronDown className="w-3.5 h-3.5" /> : <ChevronRight className="w-3.5 h-3.5" />}
              </button>

              {isExpanded && (
                <div className="pl-4 space-y-0.5">
                  {group.children.map((child) => {
                    const ChildIcon = child.icon;
                    const badgeCount = child.badgeKey ? badges[child.badgeKey] : 0;
                    return (
                      <NavLink
                        key={child.code}
                        to={child.path}
                        className={({ isActive }) =>
                          `flex items-center justify-between px-3 py-2 rounded-lg text-xs font-medium transition ${
                            isActive
                              ? 'bg-emerald-700 text-white font-semibold'
                              : 'text-emerald-200/80 hover:bg-white/10 hover:text-white'
                          }`
                        }
                      >
                        <span className="flex items-center gap-2">
                          <ChildIcon className="w-3.5 h-3.5 shrink-0" />
                          <span>{child.label}</span>
                        </span>
                        {badgeCount > 0 && (
                          <span className="px-1.5 py-0.5 rounded-full bg-amber-400 text-slate-950 text-[10px] font-bold">
                            {badgeCount}
                          </span>
                        )}
                      </NavLink>
                    );
                  })}
                </div>
              )}
            </div>
          );
        })}
      </nav>
    </aside>
  );
}