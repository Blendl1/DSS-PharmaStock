import { Link } from 'react-router-dom';
import type { LucideIcon } from 'lucide-react';

type Tone = 'teal' | 'amber' | 'red' | 'slate';

const iconTones: Record<Tone, string> = {
  teal: 'bg-brand-50 text-brand-700',
  amber: 'bg-amber-50 text-amber-700',
  red: 'bg-red-50 text-red-700',
  slate: 'bg-slate-100 text-slate-600',
};

interface StatCardProps {
  label: string;
  value: string;
  icon: LucideIcon;
  tone?: Tone;
  hint?: string;
  to?: string;
}

export function StatCard({ label, value, icon: Icon, tone = 'teal', hint, to }: StatCardProps) {
  const body = (
    <div className="card flex h-full items-start gap-4 p-5 transition hover:border-brand-200">
      <div className={`rounded-lg p-2.5 ${iconTones[tone]}`}>
        <Icon className="h-5 w-5" />
      </div>
      <div className="min-w-0">
        <p className="text-sm text-slate-500">{label}</p>
        <p className="mt-1 text-2xl font-semibold tabular-nums text-slate-900">{value}</p>
        {hint && <p className="mt-0.5 text-xs text-slate-400">{hint}</p>}
      </div>
    </div>
  );

  return to ? <Link to={to} className="block">{body}</Link> : body;
}
