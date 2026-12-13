import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { formatMoney, formatNumber } from '@/shared/format';
import { chart } from './chartTheme';
import { ChartCard } from './ChartCard';
import type { CategoryStock } from '../types';

/** One series, so one color for every bar; categories are sorted by units. */
export function StockByCategoryChart({ data, className }: { data: CategoryStock[]; className?: string }) {
  const rows = [...data].sort((a, b) => b.units - a.units);
  const height = Math.max(180, rows.length * 34 + 40);

  return (
    <ChartCard
      className={className}
      title="Available units by category"
      subtitle="Expired and removed stock is excluded."
      chart={
        rows.length === 0 ? (
          <p className="py-8 text-center text-sm text-slate-500">No stock yet.</p>
        ) : (
          <ResponsiveContainer width="100%" height={height}>
            <BarChart data={rows} layout="vertical" margin={{ top: 4, right: 24, bottom: 4, left: 8 }} barCategoryGap={8}>
              <CartesianGrid horizontal={false} stroke={chart.grid} />
              <XAxis type="number" tick={chart.tick} axisLine={false} tickLine={false} allowDecimals={false} />
              <YAxis type="category" dataKey="categoryName" tick={chart.tick} axisLine={false} tickLine={false} width={120} />
              <Tooltip
                cursor={{ fill: '#f1f5f9' }}
                formatter={(value) => [formatNumber(Number(value)), 'Units']}
                labelStyle={{ color: chart.text, fontWeight: 600 }}
              />
              <Bar isAnimationActive={false} dataKey="units" name="Units" fill={chart.series1} radius={chart.barRadiusHorizontal} maxBarSize={22} />
            </BarChart>
          </ResponsiveContainer>
        )
      }
      table={
        <table className="table">
          <thead>
            <tr>
              <th>Category</th>
              <th className="num">Medicines</th>
              <th className="num">Units</th>
              <th className="num">Value at cost</th>
            </tr>
          </thead>
          <tbody>
            {rows.map((r) => (
              <tr key={r.categoryId}>
                <td>{r.categoryName}</td>
                <td className="num">{r.medicineCount}</td>
                <td className="num">{formatNumber(r.units)}</td>
                <td className="num">{formatMoney(r.value)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      }
    />
  );
}
