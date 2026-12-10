import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { AlertOctagon, Gauge, HandCoins, MapPin, Package, Plus, Settings2 } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Badge } from '@/components/Badge';
import { StatCard } from '@/components/StatCard';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { formatNumber } from '@/shared/format';
import { batchApi, inventoryApi } from '../api';
import { AddBatchModal } from '../components/AddBatchModal';
import { AdjustBatchModal } from '../components/AdjustBatchModal';
import { BatchTable } from '../components/BatchTable';
import { DispenseModal } from '../components/DispenseModal';
import { StockSettingsModal } from '../components/StockSettingsModal';
import type { Batch } from '../types';

type Dialog = { kind: 'dispense' } | { kind: 'add' } | { kind: 'settings' } | { kind: 'adjust'; batch: Batch } | { kind: 'remove'; batch: Batch };

export function MedicineStockPage() {
  const { medicineId } = useParams();
  const id = Number(medicineId);
  const { canManage } = useAuth();
  const toast = useToast();
  const [dialog, setDialog] = useState<Dialog | null>(null);
  const [showClosed, setShowClosed] = useState(false);

  const { data: stock, loading, error, reload } = useAsync(() => inventoryApi.getMedicineStock(id), [id]);

  if (loading && !stock) return <LoadingState />;
  if (error || !stock) return <ErrorState message={error ?? 'Medicine not found.'} onRetry={reload} />;

  const close = () => setDialog(null);
  const closeAndReload = () => {
    setDialog(null);
    reload();
  };
  const batches = showClosed ? stock.batches : stock.batches.filter((b) => b.status === 'Active' || b.status === 'Expired');

  return (
    <>
      <PageHeader
        title={stock.medicineName}
        subtitle={
          <span className="space-x-2">
            <span>{stock.categoryName}</span>
            {!stock.isActive && <Badge>Inactive</Badge>}
            <Link to={`/medicines/${stock.medicineId}`} className="text-brand-700 hover:underline">Catalog details</Link>
          </span>
        }
        backTo="/inventory"
        actions={
          <>
            {canManage && (
              <>
                <button type="button" className="btn-secondary" onClick={() => setDialog({ kind: 'settings' })}>
                  <Settings2 className="h-4 w-4" /> Settings
                </button>
                <button type="button" className="btn-secondary" onClick={() => setDialog({ kind: 'add' })}>
                  <Plus className="h-4 w-4" /> Add batch
                </button>
              </>
            )}
            <button type="button" className="btn-primary" disabled={stock.availableQuantity === 0} onClick={() => setDialog({ kind: 'dispense' })}>
              <HandCoins className="h-4 w-4" /> Dispense
            </button>
          </>
        }
      />

      <div className="mb-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <StatCard icon={Package} label="Available units" value={formatNumber(stock.availableQuantity)} tone={stock.isLowStock ? 'red' : 'teal'} hint={stock.isLowStock ? 'Below minimum level' : undefined} />
        <StatCard icon={Gauge} label="Minimum level" value={formatNumber(stock.minimumStockLevel)} tone="slate" />
        <StatCard icon={AlertOctagon} label="Expired units on shelf" value={formatNumber(stock.expiredQuantity)} tone={stock.expiredQuantity > 0 ? 'red' : 'slate'} />
        <StatCard icon={MapPin} label="Storage location" value={stock.storageLocation ?? '—'} tone="slate" />
      </div>

      <div className="card">
        <div className="flex items-center justify-between border-b border-slate-200 px-5 py-3.5">
          <h2 className="font-semibold text-slate-900">Batches (earliest expiry first)</h2>
          <label className="flex items-center gap-2 text-sm text-slate-600">
            <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={showClosed} onChange={(e) => setShowClosed(e.target.checked)} />
            Show depleted and removed
          </label>
        </div>
        {batches.length === 0 ? (
          <p className="p-5 text-sm text-slate-500">No batches to show.</p>
        ) : (
          <BatchTable
            batches={batches}
            showMedicine={false}
            onAdjust={canManage ? (batch) => setDialog({ kind: 'adjust', batch }) : undefined}
            onRemoveExpired={canManage ? (batch) => setDialog({ kind: 'remove', batch }) : undefined}
          />
        )}
      </div>

      {dialog?.kind === 'dispense' && (
        <DispenseModal medicineId={stock.medicineId} medicineName={stock.medicineName} available={stock.availableQuantity} onClose={close} onDone={reload} />
      )}
      {dialog?.kind === 'add' && <AddBatchModal medicineId={stock.medicineId} onClose={close} onSaved={closeAndReload} />}
      {dialog?.kind === 'settings' && <StockSettingsModal stock={stock} onClose={close} onSaved={closeAndReload} />}
      {dialog?.kind === 'adjust' && <AdjustBatchModal batch={dialog.batch} onClose={close} onSaved={closeAndReload} />}
      <ConfirmDialog
        open={dialog?.kind === 'remove'}
        title="Remove expired batch"
        message={dialog?.kind === 'remove' ? `Write off ${dialog.batch.quantityOnHand} expired units of batch ${dialog.batch.batchNumber}? This is recorded in the stock movement history.` : ''}
        confirmLabel="Remove"
        danger
        onClose={close}
        onConfirm={async () => {
          if (dialog?.kind !== 'remove') return;
          await batchApi.removeExpired(dialog.batch.id, 'Expired stock removed');
          toast.success(`Batch ${dialog.batch.batchNumber} removed from stock.`);
          reload();
        }}
      />
    </>
  );
}
