import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Pencil, Plus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Badge } from '@/components/Badge';
import { Pagination } from '@/components/Pagination';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { formatDateTime } from '@/shared/format';
import { supplierApi, supplyApi } from '../api';
import { SupplierFormModal } from '../components/SupplierFormModal';
import { SuppliesTable } from '../components/SuppliesTable';

export function SupplierDetailsPage() {
  const { id } = useParams();
  const supplierId = Number(id);
  const { canManage } = useAuth();
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState(false);

  const supplier = useAsync(() => supplierApi.getById(supplierId), [supplierId]);
  const supplies = useAsync(() => supplyApi.search({ supplierId, page, pageSize: 10 }), [supplierId, page]);

  if (supplier.loading) return <LoadingState />;
  if (supplier.error || !supplier.data) return <ErrorState message={supplier.error ?? 'Supplier not found.'} />;

  const s = supplier.data;

  return (
    <>
      <PageHeader
        title={s.name}
        subtitle={s.isActive ? <Badge tone="green">Active</Badge> : <Badge>Inactive</Badge>}
        backTo="/suppliers"
        actions={
          canManage && (
            <>
              <button type="button" className="btn-secondary" onClick={() => setEditing(true)}>
                <Pencil className="h-4 w-4" /> Edit
              </button>
              {s.isActive && (
                <Link to={`/supplies/new?supplierId=${s.id}`} className="btn-primary">
                  <Plus className="h-4 w-4" /> New supply order
                </Link>
              )}
            </>
          )
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="card p-5">
          <h2 className="mb-3 font-semibold text-slate-900">Contact</h2>
          <dl className="space-y-2.5 text-sm">
            {[
              ['Contact person', s.contactPerson],
              ['Phone', s.phone],
              ['Email', s.email],
              ['Address', s.address],
              ['Added', formatDateTime(s.createdAt)],
            ].map(([label, value]) => (
              <div key={label} className="flex justify-between gap-4">
                <dt className="text-slate-500">{label}</dt>
                <dd className="text-right font-medium text-slate-800">{value || '—'}</dd>
              </div>
            ))}
          </dl>
        </div>

        <div className="card lg:col-span-2">
          <h2 className="border-b border-slate-200 px-5 py-3.5 font-semibold text-slate-900">Supplies from this supplier</h2>
          {supplies.loading && !supplies.data ? (
            <LoadingState />
          ) : supplies.error ? (
            <ErrorState message={supplies.error} onRetry={supplies.reload} />
          ) : supplies.data?.items.length === 0 ? (
            <EmptyState title="No supplies yet" />
          ) : (
            supplies.data && (
              <>
                <SuppliesTable supplies={supplies.data.items} showSupplier={false} />
                <Pagination page={supplies.data.page} totalPages={supplies.data.totalPages} totalCount={supplies.data.totalCount} onPageChange={setPage} />
              </>
            )
          )}
        </div>
      </div>

      {editing && (
        <SupplierFormModal
          supplier={s}
          onClose={() => setEditing(false)}
          onSaved={() => {
            setEditing(false);
            supplier.reload();
          }}
        />
      )}
    </>
  );
}
