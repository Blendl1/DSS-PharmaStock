import { useState } from 'react';
import { CalendarClock, RefreshCw, Trash2 } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { getErrorMessage } from '@/shared/errors';
import { formatNumber } from '@/shared/format';
import { batchApi, expirationApi } from '../api';
import { BatchTable } from '../components/BatchTable';
import type { Batch } from '../types';

const WINDOWS = [7, 30, 60, 90];

export function ExpirationPage() {
  const { canManage } = useAuth();
  const toast = useToast();
  const [days, setDays] = useState(30);
  const [checking, setChecking] = useState(false);
  const [confirmAll, setConfirmAll] = useState(false);
  const [toRemove, setToRemove] = useState<Batch | null>(null);

  const expiring = useAsync(() => expirationApi.getExpiring(days), [days]);
  const expired = useAsync(() => expirationApi.getExpired(), []);

  const reloadAll = () => {
    expiring.reload();
    expired.reload();
  };

  const runCheck = async () => {
    setChecking(true);
    try {
      const r = await expirationApi.runCheck();
      toast.success(`Check complete: ${r.newlyExpiredBatches} newly expired, ${r.expiringSoonBatches} expiring soon, ${r.lowStockMedicines} low on stock.`);
      reloadAll();
    } catch (err) {
      toast.error(getErrorMessage(err));
    } finally {
      setChecking(false);
    }
  };

  const expiredUnits = expired.data?.reduce((sum, b) => sum + b.quantityOnHand, 0) ?? 0;

  return (
    <>
      <PageHeader
        title="Expiration"
        subtitle="Batches close to their expiration date and expired stock that must be taken off the shelf."
        actions={
          canManage && (
            <button type="button" className="btn-secondary" onClick={runCheck} disabled={checking}>
              <RefreshCw className={`h-4 w-4 ${checking ? 'animate-spin' : ''}`} /> Run expiration check
            </button>
          )
        }
      />

      <section className="card mb-6">
        <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 px-5 py-3.5">
          <h2 className="font-semibold text-slate-900">Expiring soon</h2>
          <div className="flex gap-1" role="group" aria-label="Expiration window">
            {WINDOWS.map((w) => (
              <button key={w} type="button" className={w === days ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'} onClick={() => setDays(w)}>
                {w} days
              </button>
            ))}
          </div>
        </div>
        {expiring.loading && !expiring.data ? (
          <LoadingState />
        ) : expiring.error ? (
          <ErrorState message={expiring.error} onRetry={expiring.reload} />
        ) : expiring.data?.length === 0 ? (
          <EmptyState icon={CalendarClock} title={`Nothing expires in the next ${days} days`} />
        ) : (
          expiring.data && <BatchTable batches={expiring.data} />
        )}
      </section>

      <section className="card">
        <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 px-5 py-3.5">
          <div>
            <h2 className="font-semibold text-slate-900">Expired, still on the shelf</h2>
            {expired.data && expired.data.length > 0 && (
              <p className="text-sm text-slate-500">{expired.data.length} batches, {formatNumber(expiredUnits)} units. These are excluded from available stock.</p>
            )}
          </div>
          {canManage && expired.data && expired.data.length > 0 && (
            <button type="button" className="btn-danger btn-sm" onClick={() => setConfirmAll(true)}>
              <Trash2 className="h-4 w-4" /> Remove all expired
            </button>
          )}
        </div>
        {expired.loading && !expired.data ? (
          <LoadingState />
        ) : expired.error ? (
          <ErrorState message={expired.error} onRetry={expired.reload} />
        ) : expired.data?.length === 0 ? (
          <EmptyState title="No expired stock" message="All batches on the shelf are within their expiration date." />
        ) : (
          expired.data && <BatchTable batches={expired.data} onRemoveExpired={canManage ? setToRemove : undefined} />
        )}
      </section>

      <ConfirmDialog
        open={confirmAll}
        title="Remove all expired stock"
        message={`Write off ${formatNumber(expiredUnits)} expired units from ${expired.data?.length ?? 0} batches? Each removal is recorded in the stock movement history.`}
        confirmLabel="Remove all"
        danger
        onClose={() => setConfirmAll(false)}
        onConfirm={async () => {
          const removed = await expirationApi.removeAll();
          toast.success(`${removed} expired batches removed.`);
          reloadAll();
        }}
      />
      <ConfirmDialog
        open={!!toRemove}
        title="Remove expired batch"
        message={`Write off ${toRemove?.quantityOnHand} units of ${toRemove?.medicineName}, batch ${toRemove?.batchNumber}?`}
        confirmLabel="Remove"
        danger
        onClose={() => setToRemove(null)}
        onConfirm={async () => {
          await batchApi.removeExpired(toRemove!.id, 'Expired stock removed');
          toast.success(`Batch ${toRemove!.batchNumber} removed.`);
          reloadAll();
        }}
      />
    </>
  );
}
