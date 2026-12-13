import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeftRight } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Pagination } from '@/components/Pagination';
import { Badge, type BadgeTone } from '@/components/Badge';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { formatDateTime, humanize, todayIso } from '@/shared/format';
import { medicineApi } from '@/modules/medicine/api';
import { inventoryApi } from '../api';
import { MOVEMENT_TYPES, type MovementQuery, type MovementType } from '../types';

const tones: Record<MovementType, BadgeTone> = {
  Receipt: 'green',
  Dispense: 'blue',
  Adjustment: 'amber',
  ExpiredRemoval: 'red',
};

export function MovementHistoryPage() {
  const [filters, setFilters] = useState<MovementQuery>({ from: todayIso(-90), to: todayIso(), page: 1, pageSize: 20 });
  const { data, loading, error, reload } = useAsync(() => inventoryApi.getMovements(filters), [JSON.stringify(filters)]);
  const { data: medicines } = useAsync(() => medicineApi.listActive(), []);

  const setFilter = <K extends keyof MovementQuery>(key: K, value: MovementQuery[K]) =>
    setFilters((f) => ({ ...f, [key]: value, page: 1 }));

  return (
    <>
      <PageHeader title="Stock movements" subtitle="Every change to a batch quantity: receipts, dispensing, adjustments and write-offs." />

      <div className="card">
        <div className="flex flex-wrap items-end gap-3 border-b border-slate-200 p-4">
          <div>
            <label className="label" htmlFor="m-from">From</label>
            <input id="m-from" type="date" className="input" value={filters.from ?? ''} onChange={(e) => setFilter('from', e.target.value)} />
          </div>
          <div>
            <label className="label" htmlFor="m-to">To</label>
            <input id="m-to" type="date" className="input" value={filters.to ?? ''} onChange={(e) => setFilter('to', e.target.value)} />
          </div>
          <div>
            <label className="label" htmlFor="m-med">Medicine</label>
            <select id="m-med" className="input" value={filters.medicineId ?? ''} onChange={(e) => setFilter('medicineId', e.target.value ? Number(e.target.value) : '')}>
              <option value="">All medicines</option>
              {medicines?.map((m) => <option key={m.id} value={m.id}>{m.name} {m.strength}</option>)}
            </select>
          </div>
          <div>
            <label className="label" htmlFor="m-type">Type</label>
            <select id="m-type" className="input" value={filters.type ?? ''} onChange={(e) => setFilter('type', e.target.value as MovementType | '')}>
              <option value="">All types</option>
              {MOVEMENT_TYPES.map((t) => <option key={t} value={t}>{humanize(t)}</option>)}
            </select>
          </div>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.items.length === 0 ? (
          <EmptyState icon={ArrowLeftRight} title="No movements in this period" />
        ) : (
          data && (
            <>
              <div className="overflow-x-auto">
                <table className="table">
                  <thead>
                    <tr>
                      <th>When</th>
                      <th>Medicine</th>
                      <th>Batch</th>
                      <th>Type</th>
                      <th className="num">Change</th>
                      <th>Reason</th>
                      <th>By</th>
                    </tr>
                  </thead>
                  <tbody>
                    {data.items.map((m) => (
                      <tr key={m.id}>
                        <td>{formatDateTime(m.occurredAt)}</td>
                        <td>
                          <Link to={`/inventory/${m.medicineId}`} className="text-brand-700 hover:underline">{m.medicineName}</Link>
                        </td>
                        <td>{m.batchNumber}</td>
                        <td><Badge tone={tones[m.movementType]}>{humanize(m.movementType)}</Badge></td>
                        <td className={`num font-medium ${m.quantityChange < 0 ? 'text-red-600' : 'text-emerald-700'}`}>
                          {m.quantityChange > 0 ? `+${m.quantityChange}` : m.quantityChange}
                        </td>
                        <td className="max-w-xs truncate" title={m.reason ?? undefined}>{m.reason ?? '—'}</td>
                        <td>{m.performedBy}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <Pagination page={data.page} totalPages={data.totalPages} totalCount={data.totalCount} onPageChange={(p) => setFilters((f) => ({ ...f, page: p }))} />
            </>
          )
        )}
      </div>
    </>
  );
}
