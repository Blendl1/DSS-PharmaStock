import { useState } from 'react';
import { Boxes, Plus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { SearchInput } from '@/components/SearchInput';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { useDebounce } from '@/hooks/useDebounce';
import { formatNumber } from '@/shared/format';
import { categoryApi } from '@/modules/medicine/api';
import { inventoryApi } from '../api';
import { AddBatchModal } from '../components/AddBatchModal';
import { StockTable } from '../components/StockTable';

export function InventoryOverviewPage() {
  const { canManage } = useAuth();
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState<number | ''>('');
  const [lowStockOnly, setLowStockOnly] = useState(false);
  const [adding, setAdding] = useState(false);
  const debouncedSearch = useDebounce(search);

  const { data, loading, error, reload } = useAsync(
    () => inventoryApi.getOverview({ search: debouncedSearch, categoryId, lowStockOnly }),
    [debouncedSearch, categoryId, lowStockOnly],
  );
  const { data: categories } = useAsync(() => categoryApi.getAll(), []);

  const totalUnits = data?.reduce((sum, i) => sum + i.availableQuantity, 0) ?? 0;

  return (
    <>
      <PageHeader
        title="Stock overview"
        subtitle="Available quantities are calculated from batches that are active, not empty and not expired."
        actions={
          canManage && (
            <button type="button" className="btn-primary" onClick={() => setAdding(true)}>
              <Plus className="h-4 w-4" /> Add batch
            </button>
          )
        }
      />

      <div className="card">
        <div className="flex flex-wrap items-center gap-3 border-b border-slate-200 p-4">
          <SearchInput value={search} onChange={setSearch} placeholder="Search medicines" />
          <select className="input w-auto" aria-label="Category" value={categoryId} onChange={(e) => setCategoryId(e.target.value ? Number(e.target.value) : '')}>
            <option value="">All categories</option>
            {categories?.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
          </select>
          <label className="flex items-center gap-2 text-sm text-slate-600">
            <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={lowStockOnly} onChange={(e) => setLowStockOnly(e.target.checked)} />
            Low stock only
          </label>
          {data && <span className="ml-auto text-sm text-slate-500">{data.length} medicines · {formatNumber(totalUnits)} units available</span>}
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={Boxes} title="No medicines match the filters" />
        ) : (
          data && <StockTable items={data} />
        )}
      </div>

      {adding && <AddBatchModal onClose={() => setAdding(false)} onSaved={() => { setAdding(false); reload(); }} />}
    </>
  );
}
