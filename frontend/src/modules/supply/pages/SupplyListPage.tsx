import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ClipboardList, Plus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { SearchInput } from '@/components/SearchInput';
import { Pagination } from '@/components/Pagination';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { useDebounce } from '@/hooks/useDebounce';
import { supplierApi, supplyApi } from '../api';
import { SuppliesTable } from '../components/SuppliesTable';
import type { SupplyQuery, SupplyStatus } from '../types';

export function SupplyListPage() {
  const { canManage } = useAuth();
  const [search, setSearch] = useState('');
  const [filters, setFilters] = useState<SupplyQuery>({ page: 1, pageSize: 15 });
  const debouncedSearch = useDebounce(search);

  const query = { ...filters, search: debouncedSearch };
  const { data, loading, error, reload } = useAsync(() => supplyApi.search(query), [JSON.stringify(query)]);
  const { data: suppliers } = useAsync(() => supplierApi.getAll('', true), []);

  const setFilter = <K extends keyof SupplyQuery>(key: K, value: SupplyQuery[K]) =>
    setFilters((f) => ({ ...f, [key]: value, page: 1 }));

  return (
    <>
      <PageHeader
        title="Supply orders"
        subtitle="Orders placed with suppliers and deliveries waiting to be received."
        actions={
          canManage && (
            <Link to="/supplies/new" className="btn-primary">
              <Plus className="h-4 w-4" /> New supply order
            </Link>
          )
        }
      />

      <div className="card">
        <div className="flex flex-wrap items-center gap-3 border-b border-slate-200 p-4">
          <SearchInput value={search} onChange={(v) => { setSearch(v); setFilter('page', 1); }} placeholder="Reference or supplier" />
          <select className="input w-auto" aria-label="Status" value={filters.status ?? ''} onChange={(e) => setFilter('status', e.target.value as SupplyStatus | '')}>
            <option value="">All statuses</option>
            <option value="Ordered">Ordered</option>
            <option value="Received">Received</option>
            <option value="Cancelled">Cancelled</option>
          </select>
          <select className="input w-auto" aria-label="Supplier" value={filters.supplierId ?? ''} onChange={(e) => setFilter('supplierId', e.target.value ? Number(e.target.value) : '')}>
            <option value="">All suppliers</option>
            {suppliers?.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
          </select>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.items.length === 0 ? (
          <EmptyState icon={ClipboardList} title="No supply orders found" />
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
