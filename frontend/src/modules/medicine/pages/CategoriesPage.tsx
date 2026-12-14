import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Pencil, Plus, Tags, Trash2 } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { categoryApi } from '../api';
import { CategoryFormModal } from '../components/CategoryFormModal';
import type { Category } from '../types';

export function CategoriesPage() {
  const { canManage, hasRole } = useAuth();
  const toast = useToast();
  const { data, loading, error, reload } = useAsync(() => categoryApi.getAll(), []);

  const [editing, setEditing] = useState<Category | 'new' | null>(null);
  const [toDelete, setToDelete] = useState<Category | null>(null);

  return (
    <>
      <PageHeader
        title="Categories"
        subtitle="Groups used to organise the catalog and filter reports."
        actions={
          canManage && (
            <button type="button" className="btn-primary" onClick={() => setEditing('new')}>
              <Plus className="h-4 w-4" /> Add category
            </button>
          )
        }
      />

      <div className="card overflow-x-auto">
        {loading ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={Tags} title="No categories yet" />
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Description</th>
                <th className="num">Medicines</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data?.map((c) => (
                <tr key={c.id}>
                  <td className="font-medium">{c.name}</td>
                  <td className="whitespace-normal text-slate-500">{c.description ?? '—'}</td>
                  <td className="num">
                    <Link to={`/medicines?categoryId=${c.id}`} className="text-brand-700 hover:underline">{c.medicineCount}</Link>
                  </td>
                  <td className="text-right">
                    {canManage && (
                      <button type="button" className="btn-ghost btn-sm" title="Edit" onClick={() => setEditing(c)}>
                        <Pencil className="h-4 w-4" />
                      </button>
                    )}
                    {hasRole('Admin') && (
                      <button type="button" className="btn-ghost btn-sm text-red-600" title="Delete" onClick={() => setToDelete(c)}>
                        <Trash2 className="h-4 w-4" />
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {editing && (
        <CategoryFormModal
          category={editing === 'new' ? null : editing}
          onClose={() => setEditing(null)}
          onSaved={() => {
            setEditing(null);
            reload();
          }}
        />
      )}

      <ConfirmDialog
        open={!!toDelete}
        title="Delete category"
        message={`Delete the category "${toDelete?.name}"? Categories that still contain medicines cannot be deleted.`}
        confirmLabel="Delete"
        danger
        onClose={() => setToDelete(null)}
        onConfirm={async () => {
          await categoryApi.remove(toDelete!.id);
          toast.success('Category deleted.');
          reload();
        }}
      />
    </>
  );
}
