import { Link } from 'react-router-dom';
import { AlertOctagon, AlertTriangle, Boxes, CalendarClock, ClipboardList, Pill } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { StatCard } from '@/components/StatCard';
import { Badge } from '@/components/Badge';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { formatDate, formatMoney, formatNumber } from '@/shared/format';
import { SupplyStatusBadge } from '@/modules/supply/components/SupplyStatusBadge';
import { statisticsApi } from '../api';
import { StockByCategoryChart } from '../components/StockByCategoryChart';

export function DashboardPage() {
  const { user } = useAuth();
  const { data, loading, error, reload } = useAsync(() => statisticsApi.getDashboard(), []);
  const categories = useAsync(() => statisticsApi.getStockByCategory(), []);

  if (loading) return <LoadingState />;
  if (error || !data) return <ErrorState message={error ?? 'The dashboard could not be loaded.'} onRetry={reload} />;

  return (
    <>
      <PageHeader title={`Welcome, ${user?.fullName ?? ''}`} subtitle="Current state of the pharmacy's stock." />

      <div className="mb-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <StatCard icon={Pill} label="Medicines in catalog" value={formatNumber(data.totalMedicines)} hint="Active medicines" to="/medicines" />
        <StatCard icon={Boxes} label="Available stock" value={formatNumber(data.totalAvailableStock)} hint={`Units, worth ${formatMoney(data.totalStockValue)} at cost`} to="/inventory" />
        <StatCard icon={ClipboardList} label="Pending supplies" value={formatNumber(data.pendingSupplies)} tone="slate" hint="Ordered, not yet received" to="/supplies" />
        <StatCard icon={AlertTriangle} label="Low stock" value={formatNumber(data.lowStockCount)} tone={data.lowStockCount > 0 ? 'amber' : 'slate'} hint="Medicines below minimum level" to="/low-stock" />
        <StatCard icon={CalendarClock} label="Expiring soon" value={formatNumber(data.expiringSoonCount)} tone={data.expiringSoonCount > 0 ? 'amber' : 'slate'} hint={`Batches within ${data.expirationWarningDays} days`} to="/expiration" />
        <StatCard icon={AlertOctagon} label="Expired batches" value={formatNumber(data.expiredBatchCount)} tone={data.expiredBatchCount > 0 ? 'red' : 'slate'} hint="Still on the shelf" to="/expiration" />
      </div>

      <div className="mb-6 grid gap-6 lg:grid-cols-2">
        <section className="card">
          <div className="flex items-center justify-between border-b border-slate-200 px-5 py-3.5">
            <h2 className="font-semibold text-slate-900">Low stock</h2>
            <Link to="/low-stock" className="text-sm text-brand-700 hover:underline">View all</Link>
          </div>
          {data.lowStockItems.length === 0 ? (
            <p className="p-5 text-sm text-slate-500">All medicines are above their minimum level.</p>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Medicine</th>
                  <th className="num">Available</th>
                  <th className="num">Minimum</th>
                </tr>
              </thead>
              <tbody>
                {data.lowStockItems.map((i) => (
                  <tr key={i.medicineId}>
                    <td><Link to={`/inventory/${i.medicineId}`} className="text-brand-700 hover:underline">{i.medicineName}</Link></td>
                    <td className="num font-semibold text-red-600">{formatNumber(i.availableQuantity)}</td>
                    <td className="num">{formatNumber(i.minimumStockLevel)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </section>

        <section className="card">
          <div className="flex items-center justify-between border-b border-slate-200 px-5 py-3.5">
            <h2 className="font-semibold text-slate-900">Expiring soon</h2>
            <Link to="/expiration" className="text-sm text-brand-700 hover:underline">View all</Link>
          </div>
          {data.expiringItems.length === 0 ? (
            <p className="p-5 text-sm text-slate-500">Nothing expires in the next {data.expirationWarningDays} days.</p>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Medicine</th>
                  <th>Batch</th>
                  <th>Expires</th>
                  <th className="num">Units</th>
                </tr>
              </thead>
              <tbody>
                {data.expiringItems.map((i) => (
                  <tr key={i.batchId}>
                    <td><Link to={`/inventory/${i.medicineId}`} className="text-brand-700 hover:underline">{i.medicineName}</Link></td>
                    <td>{i.batchNumber}</td>
                    <td>
                      {formatDate(i.expirationDate)}{' '}
                      <Badge tone={i.daysLeft <= 7 ? 'red' : 'amber'}>{i.daysLeft} d</Badge>
                    </td>
                    <td className="num">{formatNumber(i.quantity)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </section>
      </div>

      <div className="grid gap-6 lg:grid-cols-5">
        <section className="card lg:col-span-3">
          <div className="flex items-center justify-between border-b border-slate-200 px-5 py-3.5">
            <h2 className="font-semibold text-slate-900">Recent supplies</h2>
            <Link to="/supplies" className="text-sm text-brand-700 hover:underline">View all</Link>
          </div>
          {data.recentSupplies.length === 0 ? (
            <p className="p-5 text-sm text-slate-500">No supplies recorded yet.</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="table">
                <thead>
                  <tr>
                    <th>Reference</th>
                    <th>Supplier</th>
                    <th>Date</th>
                    <th>Status</th>
                    <th className="num">Cost</th>
                  </tr>
                </thead>
                <tbody>
                  {data.recentSupplies.map((s) => (
                    <tr key={s.id}>
                      <td><Link to={`/supplies/${s.id}`} className="font-medium text-brand-700 hover:underline">{s.referenceNumber}</Link></td>
                      <td>{s.supplierName}</td>
                      <td>{formatDate(s.date)}</td>
                      <td><SupplyStatusBadge status={s.status} /></td>
                      <td className="num">{formatMoney(s.totalCost)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>

        <div className="lg:col-span-2">
          {categories.data ? (
            <StockByCategoryChart data={categories.data} />
          ) : categories.error ? (
            <ErrorState message={categories.error} onRetry={categories.reload} />
          ) : (
            <LoadingState />
          )}
        </div>
      </div>
    </>
  );
}
