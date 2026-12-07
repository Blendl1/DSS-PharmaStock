import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Pencil, Plus, Trash2, Truck } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { SearchInput } from '@/components/SearchInput';
import { Badge } from '@/components/Badge';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { useDebounce } from '@/hooks/useDebounce';
import { supplierApi } from '../api';
import { SupplierFormModal } from '../components/SupplierFormModal';
import type { Supplier } from '../types';

export function SupplierListPage() {
  const { canManage, hasRole } = useAuth();
  const toast = useToast();

  const [search, setSearch] = useState('');
  const [includeInactive, setIncludeInactive] = useState(false);
  const [editing, setEditing] = useState<Supplier | 'new' | null>(null);
  const [toDelete, setToDelete] = useState<Supplier | null>(null);
  const debouncedSearch = useDebounce(search);

  const { data, loading, error, reload } = useAsync(
    () => supplierApi.getAll(debouncedSearch, includeInactive),
    [debouncedSearch, includeInactive],
  );

  return (
    <>
      <PageHeader
        title="Suppliers"
        subtitle="Wholesalers and distributors the pharmacy orders from."
        actions={
          canManage && (
            <button type="button" className="btn-primary" onClick={() => setEditing('new')}>
              <Plus className="h-4 w-4" /> Add supplier
            </button>
          )
        }
      />

      <div className="card">
        <div className="flex flex-wrap items-center gap-4 border-b border-slate-200 p-4">
          <SearchInput value={search} onChange={setSearch} placeholder="Name, contact or email" />
          <label className="flex items-center gap-2 text-sm text-slate-600">
            <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={includeInactive} onChange={(e) => setIncludeInactive(e.target.checked)} />
            Show inactive suppliers
          </label>
        </div>

        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={Truck} title="No suppliers found" />
        ) : (
          <div className="overflow-x-auto">
            <table className="table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Contact person</th>
                  <th>Phone</th>
                  <th>Email</th>
                  <th>Status</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {data?.map((s) => (
                  <tr key={s.id}>
                    <td>
                      <Link to={`/suppliers/${s.id}`} className="font-medium text-brand-700 hover:underline">{s.name}</Link>
                    </td>
                    <td>{s.contactPerson ?? '—'}</td>
                    <td>{s.phone ?? '—'}</td>
                    <td>{s.email ?? '—'}</td>
                    <td>{s.isActive ? <Badge tone="green">Active</Badge> : <Badge>Inactive</Badge>}</td>
                    <td className="text-right">
                      {canManage && (
                        <button type="button" className="btn-ghost btn-sm" title="Edit" onClick={() => setEditing(s)}>
                          <Pencil className="h-4 w-4" />
                        </button>
                      )}
                      {hasRole('Admin') && (
                        <button type="button" className="btn-ghost btn-sm text-red-600" title="Delete" onClick={() => setToDelete(s)}>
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
      </div>

      {editing && (
        <SupplierFormModal
          supplier={editing === 'new' ? null : editing}
          onClose={() => setEditing(null)}
          onSaved={() => {
            setEditing(null);
            reload();
          }}
        />
      )}

      <ConfirmDialog
        open={!!toDelete}
        title="Delete supplier"
        message={`Delete ${toDelete?.name}? Suppliers with supply history are deactivated instead of deleted.`}
        confirmLabel="Delete"
        danger
        onClose={() => setToDelete(null)}
        onConfirm={async () => {
          const result = await supplierApi.remove(toDelete!.id);
          toast.success(result.message);
          reload();
        }}
      />
    </>
  );
}
