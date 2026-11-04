import { NavLink } from 'react-router-dom';
import {
  AlertTriangle,
  Bell,
  BarChart3,
  Boxes,
  CalendarClock,
  ClipboardList,
  FileText,
  History,
  LayoutDashboard,
  Layers,
  Pill,
  Tags,
  Truck,
  Users,
  ArrowLeftRight,
  type LucideIcon,
} from 'lucide-react';
import { useAuth } from '@/hooks/useAuth';
import type { Role } from '@/types/auth';

interface NavItem {
  to: string;
  label: string;
  icon: LucideIcon;
  roles?: Role[];
  end?: boolean;
}

interface NavSection {
  title: string;
  items: NavItem[];
}

const managers: Role[] = ['Admin', 'Pharmacist'];

const sections: NavSection[] = [
  { title: 'Overview', items: [{ to: '/', label: 'Dashboard', icon: LayoutDashboard, end: true }] },
  {
    title: 'Medicine catalog',
    items: [
      { to: '/medicines', label: 'Medicines', icon: Pill },
      { to: '/categories', label: 'Categories', icon: Tags },
    ],
  },
  {
    title: 'Supply',
    items: [
      { to: '/suppliers', label: 'Suppliers', icon: Truck },
      { to: '/supplies', label: 'Supply orders', icon: ClipboardList, end: true },
      { to: '/supplies/history', label: 'Supply history', icon: History },
    ],
  },
  {
    title: 'Inventory',
    items: [
      { to: '/inventory', label: 'Stock overview', icon: Boxes },
      { to: '/batches', label: 'Batches', icon: Layers },
      { to: '/expiration', label: 'Expiration', icon: CalendarClock },
      { to: '/low-stock', label: 'Low stock', icon: AlertTriangle },
      { to: '/movements', label: 'Stock movements', icon: ArrowLeftRight },
      { to: '/notifications', label: 'Notifications', icon: Bell },
    ],
  },
  {
    title: 'Reports',
    items: [
      { to: '/reports', label: 'Reports', icon: FileText, roles: managers },
      { to: '/statistics', label: 'Statistics', icon: BarChart3 },
    ],
  },
  { title: 'Administration', items: [{ to: '/users', label: 'Users', icon: Users, roles: ['Admin'] }] },
];

export function Sidebar({ onNavigate }: { onNavigate?: () => void }) {
  const { hasRole } = useAuth();

  return (
    <nav className="flex h-full flex-col overflow-y-auto bg-slate-900 px-3 py-4 text-slate-300">
      <div className="mb-6 flex items-center gap-2 px-2">
        <img src="/favicon.svg" alt="" className="h-8 w-8" />
        <div>
          <p className="text-base font-semibold text-white">PharmaStock</p>
          <p className="text-xs text-slate-400">Inventory management</p>
        </div>
      </div>

      {sections.map((section) => {
        const items = section.items.filter((item) => !item.roles || hasRole(...item.roles));
        if (items.length === 0) return null;
        return (
          <div key={section.title} className="mb-5">
            <p className="mb-1.5 px-2 text-[11px] font-semibold uppercase tracking-wider text-slate-500">{section.title}</p>
            <ul className="space-y-0.5">
              {items.map(({ to, label, icon: Icon, end }) => (
                <li key={to}>
                  <NavLink
                    to={to}
                    end={end}
                    onClick={onNavigate}
                    className={({ isActive }) =>
                      `flex items-center gap-2.5 rounded-lg px-2.5 py-2 text-sm transition ${
                        isActive ? 'bg-brand-600 text-white' : 'hover:bg-slate-800 hover:text-white'
                      }`
                    }
                  >
                    <Icon className="h-4 w-4" />
                    {label}
                  </NavLink>
                </li>
              ))}
            </ul>
          </div>
        );
      })}
    </nav>
  );
}
