import { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { Pencil, Pill, Plus, Trash2 } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { SearchInput } from '@/components/SearchInput';
import { Pagination } from '@/components/Pagination';
import { Badge } from '@/components/Badge';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { useDebounce } from '@/hooks/useDebounce';
import { formatMoney } from '@/shared/format';
import { categoryApi, medicineApi } from '../api';
import { DOSAGE_FORMS, type Medicine, type MedicineQuery } from '../types';

export function MedicineListPage() {
  const { canManage, hasRole } = useAuth();
  const toast = useToast();

  const [searchParams] = useSearchParams();
  const initialCategory = Number(searchParams.get('categoryId')) || '';

  const [search, setSearch] = useState('');
  const [filters, setFilters] = useState<MedicineQuery>({ isActive: true, categoryId: initialCategory, page: 1, pageSize: 15 });
  const [toDelete, setToDelete] = useState<Medicine | null>(null);
  const debouncedSearch = useDebounce(search);

  const query = { ...filters, search: debouncedSearch };
  const { data, loading, error, reload } = useAsync(() => medicineApi.search(query), [JSON.stringify(query)]);
  const { data: categories } = useAsync(() => categoryApi.getAll(), []);

  const setFilter = <K extends keyof MedicineQuery>(key: K, value: MedicineQuery[K]) =>
    setFilters((f) => ({ ...f, [key]: value, page: 1 }));

  return (
    <>
      <PageHeader
        title="Medicines"
        subtitle="The pharmacy's medicine catalog."
        actions={
          canManage && (
            <Link to="/medicines/new" className="btn-primary">
              <Plus className="h-4 w-4" /> Add medicine
            </Link>
          )
        }
      />

      <div className="card">
        <div className="flex flex-wrap items-center gap-3 border-b border-slate-200 p-4">
          <SearchInput value={search} onChange={(v) => { setSearch(v); setFilter('page', 1); }} placeholder="Name, ingredient, manufacturer, barcode" />
          <select className="input w-auto" aria-label="Category" value={filters.categoryId ?? ''} onChange={(e) => setFilter('categoryId', e.target.value ? Number(e.target.value) : '')}>
            <option value="">All categories</option>
            {categories?.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
          </select>
          <select className="input w-auto" aria-label="Dosage form" value={filters.dosageForm ?? ''} onChange={(e) => setFilter('dosageForm', e.target.value as MedicineQuery['dosageForm'])}>
            <option value="">All forms</option>
            {DOSAGE_FORMS.map((f) => <option key={f}>{f}</option>)}
          </select>
          <select className="input w-auto" aria-label="Prescription" value={String(filters.requiresPrescription ?? '')} onChange={(e) => setFilter('requiresPrescription', e.target.value === '' ? '' : e.target.value === 'true')}>
            <option value="">Rx and OTC</option>
            <option value="true">Prescription only</option>
            <option value="false">Over the counter</option>
          </select>
          <select className="input w-auto" aria-label="Status" value={String(filters.isActive ?? '')} onChange={(e) => setFilter('isActive', e.target.value === '' ? '' : e.target.value === 'true')}>
            <option value="true">Active</option>
            <option value="false">Inactive</option>
            <option value="">All statuses</option>
          </select>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data && data.items.length === 0 ? (
          <EmptyState icon={Pill} title="No medicines found" message="Change the filters or add a new medicine." />
        ) : (
          <div className="overflow-x-auto">
            <table className="table">
              <thead>
                <tr>
                  <th>Medicine</th>
                  <th>Active ingredient</th>
                  <th>Category</th>
                  <th>Form</th>
                  <th className="num">Price</th>
                  <th>Status</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {data?.items.map((m) => (
                  <tr key={m.id}>
                    <td>
                      <Link to={`/medicines/${m.id}`} className="font-medium text-brand-700 hover:underline">
                        {m.name} {m.strength}
                      </Link>
                      <div className="text-xs text-slate-500">{m.manufacturer}</div>
                    </td>
                    <td>{m.activeIngredient}</td>
                    <td>{m.categoryName}</td>
                    <td>{m.dosageForm}</td>
                    <td className="num">{formatMoney(m.unitPrice)}</td>
                    <td className="space-x-1">
                      {m.requiresPrescription && <Badge tone="blue">Rx</Badge>}
                      {m.isActive ? <Badge tone="green">Active</Badge> : <Badge>Inactive</Badge>}
                    </td>
                    <td className="text-right">
                      {canManage && (
                        <Link to={`/medicines/${m.id}/edit`} className="btn-ghost btn-sm" title="Edit">
                          <Pencil className="h-4 w-4" />
                        </Link>
                      )}
                      {hasRole('Admin') && (
                        <button type="button" className="btn-ghost btn-sm text-red-600" title="Delete" onClick={() => setToDelete(m)}>
                          <Trash2 className="h-4 w-4" />
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {data && (
          <Pagination page={data.page} totalPages={data.totalPages} totalCount={data.totalCount} onPageChange={(p) => setFilters((f) => ({ ...f, page: p }))} />
        )}
      </div>

      <ConfirmDialog
        open={!!toDelete}
        title="Delete medicine"
        message={`Delete ${toDelete?.name} ${toDelete?.strength}? If it already has stock or supply history it will be deactivated instead, so the history stays intact.`}
        confirmLabel="Delete"
        danger
        onClose={() => setToDelete(null)}
        onConfirm={async () => {
          const result = await medicineApi.remove(toDelete!.id);
          toast.success(result.message);
          reload();
        }}
      />
    </>
  );
}
