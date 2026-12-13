import { useState } from 'react';
import { Layers, Plus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { SearchInput } from '@/components/SearchInput';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { useDebounce } from '@/hooks/useDebounce';
import { medicineApi } from '@/modules/medicine/api';
import { batchApi } from '../api';
import { AddBatchModal } from '../components/AddBatchModal';
import { AdjustBatchModal } from '../components/AdjustBatchModal';
import { BatchTable } from '../components/BatchTable';
import { BATCH_STATUSES, type Batch, type BatchQuery, type BatchStatus } from '../types';

export function BatchesPage() {
  const { canManage } = useAuth();
  const [search, setSearch] = useState('');
  const [medicineId, setMedicineId] = useState<number | ''>('');
  const [status, setStatus] = useState<BatchStatus | ''>('Active');
  const [adding, setAdding] = useState(false);
  const [adjusting, setAdjusting] = useState<Batch | null>(null);
  const debouncedSearch = useDebounce(search);

  const query: BatchQuery = { search: debouncedSearch, medicineId, status };
  const { data, loading, error, reload } = useAsync(() => batchApi.search(query), [JSON.stringify(query)]);
  const { data: medicines } = useAsync(() => medicineApi.listActive(), []);

  return (
    <>
      <PageHeader
        title="Batches"
        subtitle="Every lot of stock with its own batch number and expiration date."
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
          <SearchInput value={search} onChange={setSearch} placeholder="Batch number" />
          <select className="input w-auto" aria-label="Medicine" value={medicineId} onChange={(e) => setMedicineId(e.target.value ? Number(e.target.value) : '')}>
            <option value="">All medicines</option>
            {medicines?.map((m) => <option key={m.id} value={m.id}>{m.name} {m.strength}</option>)}
          </select>
          <select className="input w-auto" aria-label="Status" value={status} onChange={(e) => setStatus(e.target.value as BatchStatus | '')}>
            <option value="">All statuses</option>
            {BATCH_STATUSES.map((s) => <option key={s}>{s}</option>)}
          </select>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={Layers} title="No batches found" />
        ) : (
          data && <BatchTable batches={data} onAdjust={canManage ? setAdjusting : undefined} />
        )}
      </div>

      {adding && <AddBatchModal onClose={() => setAdding(false)} onSaved={() => { setAdding(false); reload(); }} />}
      {adjusting && <AdjustBatchModal batch={adjusting} onClose={() => setAdjusting(null)} onSaved={() => { setAdjusting(null); reload(); }} />}
    </>
  );
}
