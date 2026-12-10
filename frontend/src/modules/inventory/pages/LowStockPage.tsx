import { Link } from 'react-router-dom';
import { CheckCircle2, Plus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { inventoryApi } from '../api';
import { StockTable } from '../components/StockTable';

export function LowStockPage() {
  const { canManage } = useAuth();
  const { data, loading, error, reload } = useAsync(() => inventoryApi.getOverview({ lowStockOnly: true }), []);

  return (
    <>
      <PageHeader
        title="Low stock"
        subtitle="Medicines whose available quantity is below their minimum stock level."
        actions={
          canManage && (
            <Link to="/supplies/new" className="btn-primary">
              <Plus className="h-4 w-4" /> New supply order
            </Link>
          )
        }
      />
      <div className="card">
        {loading ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={CheckCircle2} title="Stock levels are fine" message="No medicine is below its minimum level." />
        ) : (
          data && <StockTable items={data} />
        )}
      </div>
    </>
  );
}
