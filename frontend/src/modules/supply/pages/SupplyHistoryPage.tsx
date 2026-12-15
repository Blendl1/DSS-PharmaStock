import { useState } from 'react';
import { History } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Pagination } from '@/components/Pagination';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { todayIso } from '@/shared/format';
import { medicineApi } from '@/modules/medicine/api';
import { supplierApi, supplyApi } from '../api';
import { SuppliesTable } from '../components/SuppliesTable';
import type { SupplyQuery } from '../types';

/** Received deliveries, filterable by period, supplier and medicine. */
export function SupplyHistoryPage() {
  const [filters, setFilters] = useState<SupplyQuery>({
    status: 'Received',
    from: todayIso(-365),
    to: todayIso(),
    page: 1,
    pageSize: 15,
  });

  const { data, loading, error, reload } = useAsync(() => supplyApi.search(filters), [JSON.stringify(filters)]);
  const { data: suppliers } = useAsync(() => supplierApi.getAll('', true), []);
  const { data: medicines } = useAsync(() => medicineApi.listActive(), []);

  const setFilter = <K extends keyof SupplyQuery>(key: K, value: SupplyQuery[K]) =>
    setFilters((f) => ({ ...f, [key]: value, page: 1 }));

  return (
    <>
      <PageHeader title="Supply history" subtitle="Deliveries that were received into stock." />

      <div className="card">
        <div className="flex flex-wrap items-end gap-3 border-b border-slate-200 p-4">
          <div>
            <label className="label" htmlFor="h-from">From</label>
            <input id="h-from" type="date" className="input" value={filters.from ?? ''} onChange={(e) => setFilter('from', e.target.value)} />
          </div>
          <div>
            <label className="label" htmlFor="h-to">To</label>
            <input id="h-to" type="date" className="input" value={filters.to ?? ''} onChange={(e) => setFilter('to', e.target.value)} />
          </div>
          <div>
            <label className="label" htmlFor="h-supplier">Supplier</label>
            <select id="h-supplier" className="input" value={filters.supplierId ?? ''} onChange={(e) => setFilter('supplierId', e.target.value ? Number(e.target.value) : '')}>
              <option value="">All suppliers</option>
              {suppliers?.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div>
            <label className="label" htmlFor="h-medicine">Containing medicine</label>
            <select id="h-medicine" className="input" value={filters.medicineId ?? ''} onChange={(e) => setFilter('medicineId', e.target.value ? Number(e.target.value) : '')}>
              <option value="">Any medicine</option>
              {medicines?.map((m) => <option key={m.id} value={m.id}>{m.name} {m.strength}</option>)}
            </select>
          </div>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.items.length === 0 ? (
          <EmptyState icon={History} title="No received supplies in this period" />
        ) : (
          data && (
            <>
              <SuppliesTable supplies={data.items} />
              <Pagination page={data.page} totalPages={data.totalPages} totalCount={data.totalCount} onPageChange={(p) => setFilters((f) => ({ ...f, page: p }))} />
            </>
          )
        )}
      </div>
    </>
  );
}
