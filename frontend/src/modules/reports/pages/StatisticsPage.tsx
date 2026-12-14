import { useState } from 'react';
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { PageHeader } from '@/components/PageHeader';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { formatMoney, formatNumber } from '@/shared/format';
import { statisticsApi } from '../api';
import { chart } from '../components/chartTheme';
import { ChartCard } from '../components/ChartCard';
import { StockByCategoryChart } from '../components/StockByCategoryChart';
import type { PeriodStatistics } from '../types';

const MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

type View = 'monthly' | 'yearly';

function PeriodTable({ rows, label }: { rows: (PeriodStatistics & { label: string })[]; label: string }) {
  return (
    <table className="table">
      <thead>
        <tr>
          <th>{label}</th>
          <th className="num">Supplies received</th>
          <th className="num">Units received</th>
          <th className="num">Supply cost</th>
          <th className="num">Units dispensed</th>
          <th className="num">Units written off</th>
        </tr>
      </thead>
      <tbody>
        {rows.map((r) => (
          <tr key={r.period}>
            <td>{r.label}</td>
            <td className="num">{r.suppliesReceived}</td>
            <td className="num">{formatNumber(r.unitsReceived)}</td>
            <td className="num">{formatMoney(r.supplyCost)}</td>
            <td className="num">{formatNumber(r.unitsDispensed)}</td>
            <td className="num">{formatNumber(r.unitsWrittenOff)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

export function StatisticsPage() {
  const currentYear = new Date().getFullYear();
  const [view, setView] = useState<View>('monthly');
  const [year, setYear] = useState(currentYear);

  const periods = useAsync(
    () => (view === 'monthly' ? statisticsApi.getMonthly(year) : statisticsApi.getYearly()),
    [view, year],
  );
  const categories = useAsync(() => statisticsApi.getStockByCategory(), []);

  const rows = (periods.data ?? []).map((p) => ({ ...p, label: view === 'monthly' ? MONTHS[p.period - 1] : String(p.period) }));
  const periodLabel = view === 'monthly' ? 'Month' : 'Year';
  const scope = view === 'monthly' ? String(year) : 'all years';

  const totals = rows.reduce(
    (t, r) => ({ received: t.received + r.unitsReceived, dispensed: t.dispensed + r.unitsDispensed, cost: t.cost + r.supplyCost }),
    { received: 0, dispensed: 0, cost: 0 },
  );

  return (
    <>
      <PageHeader title="Statistics" subtitle="Stock flow over time, calculated from received supplies and stock movements." />

      <div className="mb-4 flex flex-wrap items-center gap-3 print:hidden">
        <div className="flex gap-1" role="group" aria-label="Period">
          <button type="button" className={view === 'monthly' ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'} onClick={() => setView('monthly')}>Monthly</button>
          <button type="button" className={view === 'yearly' ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'} onClick={() => setView('yearly')}>Yearly</button>
        </div>
        {view === 'monthly' && (
          <select className="input w-auto" aria-label="Year" value={year} onChange={(e) => setYear(Number(e.target.value))}>
            {Array.from({ length: 5 }, (_, i) => currentYear - i).map((y) => <option key={y}>{y}</option>)}
          </select>
        )}
      </div>

      {periods.loading && !periods.data ? (
        <LoadingState />
      ) : periods.error ? (
        <ErrorState message={periods.error} onRetry={periods.reload} />
      ) : (
        <>
          <div className="mb-6 grid gap-4 sm:grid-cols-3">
            {[
              ['Units received', formatNumber(totals.received)],
              ['Units dispensed', formatNumber(totals.dispensed)],
              ['Supply spending', formatMoney(totals.cost)],
            ].map(([label, value]) => (
              <div key={label} className="card p-5">
                <p className="text-sm text-slate-500">{label} <span className="text-slate-400">({scope})</span></p>
                <p className="mt-1 text-2xl font-semibold tabular-nums text-slate-900">{value}</p>
              </div>
            ))}
          </div>

          <div className="mb-6 grid gap-6 xl:grid-cols-2">
            <ChartCard
              title="Units received and dispensed"
              subtitle={`Per ${periodLabel.toLowerCase()}, ${scope}`}
              chart={
                <ResponsiveContainer width="100%" height={280}>
                  <BarChart data={rows} margin={{ top: 8, right: 8, bottom: 0, left: 0 }} barGap={2} barCategoryGap="25%">
                    <CartesianGrid vertical={false} stroke={chart.grid} />
                    <XAxis dataKey="label" tick={chart.tick} axisLine={{ stroke: chart.grid }} tickLine={false} />
                    <YAxis tick={chart.tick} axisLine={false} tickLine={false} allowDecimals={false} width={48} />
                    <Tooltip cursor={{ fill: '#f1f5f9' }} formatter={(v, name) => [formatNumber(Number(v)), name]} labelStyle={{ color: chart.text, fontWeight: 600 }} />
                    <Legend itemSorter={null} iconType="square" wrapperStyle={{ fontSize: 12, color: chart.text }} />
                    <Bar isAnimationActive={false} dataKey="unitsReceived" name="Received" fill={chart.series1} radius={chart.barRadius} maxBarSize={18} />
                    <Bar isAnimationActive={false} dataKey="unitsDispensed" name="Dispensed" fill={chart.series2} radius={chart.barRadius} maxBarSize={18} />
                  </BarChart>
                </ResponsiveContainer>
              }
              table={<PeriodTable rows={rows} label={periodLabel} />}
            />

            <ChartCard
              title="Supply spending"
              subtitle={`Cost of received supplies per ${periodLabel.toLowerCase()}, ${scope}`}
              chart={
                <ResponsiveContainer width="100%" height={280}>
                  <BarChart data={rows} margin={{ top: 8, right: 8, bottom: 0, left: 0 }} barCategoryGap="30%">
                    <CartesianGrid vertical={false} stroke={chart.grid} />
                    <XAxis dataKey="label" tick={chart.tick} axisLine={{ stroke: chart.grid }} tickLine={false} />
                    <YAxis tick={chart.tick} axisLine={false} tickLine={false} width={64} tickFormatter={(v: number) => formatNumber(v)} />
                    <Tooltip cursor={{ fill: '#f1f5f9' }} formatter={(v) => [formatMoney(Number(v)), 'Spending']} labelStyle={{ color: chart.text, fontWeight: 600 }} />
                    <Bar isAnimationActive={false} dataKey="supplyCost" name="Spending" fill={chart.series1} radius={chart.barRadius} maxBarSize={28} />
                  </BarChart>
                </ResponsiveContainer>
              }
              table={<PeriodTable rows={rows} label={periodLabel} />}
            />
          </div>
        </>
      )}

      {categories.data ? (
        <StockByCategoryChart data={categories.data} />
      ) : categories.error ? (
        <ErrorState message={categories.error} onRetry={categories.reload} />
      ) : (
        <LoadingState />
      )}
    </>
  );
}
