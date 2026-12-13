import { useState, type ReactNode } from 'react';
import { BarChart3, Table2 } from 'lucide-react';

interface ChartCardProps {
  title: string;
  subtitle?: string;
  chart: ReactNode;
  table: ReactNode;
  className?: string;
}

/** A chart with a switch to the same data as a table (for screen readers, print and exact values). */
export function ChartCard({ title, subtitle, chart, table, className = '' }: ChartCardProps) {
  const [asTable, setAsTable] = useState(false);

  return (
    <section className={`card ${className}`}>
      <div className="flex items-start justify-between gap-3 border-b border-slate-200 px-5 py-3.5">
        <div>
          <h2 className="font-semibold text-slate-900">{title}</h2>
          {subtitle && <p className="text-xs text-slate-500">{subtitle}</p>}
        </div>
        <button
          type="button"
          className="btn-ghost btn-sm print:hidden"
          onClick={() => setAsTable((v) => !v)}
          aria-pressed={asTable}
          title={asTable ? 'Show chart' : 'Show table'}
        >
          {asTable ? <BarChart3 className="h-4 w-4" /> : <Table2 className="h-4 w-4" />}
          {asTable ? 'Chart' : 'Table'}
        </button>
      </div>
      <div className="p-4">{asTable ? <div className="overflow-x-auto">{table}</div> : chart}</div>
    </section>
  );
}
