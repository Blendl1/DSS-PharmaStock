import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Ban, PackageCheck, Pencil } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { formatDate, formatDateTime, formatMoney, formatNumber } from '@/shared/format';
import { supplyApi } from '../api';
import { SupplyStatusBadge } from '../components/SupplyStatusBadge';

export function SupplyDetailsPage() {
  const { id } = useParams();
  const { canManage } = useAuth();
  const toast = useToast();
  const [confirmCancel, setConfirmCancel] = useState(false);

  const { data: supply, loading, error, reload } = useAsync(() => supplyApi.getById(Number(id)), [id]);

  if (loading) return <LoadingState />;
  if (error || !supply) return <ErrorState message={error ?? 'Supply not found.'} onRetry={reload} />;

  const isOrdered = supply.status === 'Ordered';
  const isReceived = supply.status === 'Received';

  return (
    <>
      <PageHeader
        title={`Supply ${supply.referenceNumber}`}
        subtitle={<SupplyStatusBadge status={supply.status} />}
        backTo="/supplies"
        actions={
          canManage &&
          isOrdered && (
            <>
              <button type="button" className="btn-secondary" onClick={() => setConfirmCancel(true)}>
                <Ban className="h-4 w-4" /> Cancel order
              </button>
              <Link to={`/supplies/${supply.id}/edit`} className="btn-secondary">
                <Pencil className="h-4 w-4" /> Edit
              </Link>
              <Link to={`/supplies/${supply.id}/receive`} className="btn-primary">
                <PackageCheck className="h-4 w-4" /> Receive delivery
              </Link>
            </>
          )
        }
      />

      <div className="mb-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {[
          ['Supplier', <Link key="s" to={`/suppliers/${supply.supplierId}`} className="text-brand-700 hover:underline">{supply.supplierName}</Link>],
          ['Ordered', `${formatDate(supply.orderDate)} by ${supply.createdBy}`],
          ['Expected delivery', formatDate(supply.expectedDeliveryDate)],
          ['Received', supply.receivedDate ? `${formatDateTime(supply.receivedDate)} by ${supply.receivedBy}` : '—'],
        ].map(([label, value]) => (
          <div key={label as string} className="card p-4">
            <p className="text-xs text-slate-500">{label}</p>
            <p className="mt-1 text-sm font-medium text-slate-800">{value}</p>
          </div>
        ))}
      </div>

      {supply.notes && <p className="card mb-6 p-4 text-sm text-slate-600"><span className="font-medium text-slate-800">Notes: </span>{supply.notes}</p>}

      <div className="card overflow-x-auto">
        <table className="table">
          <thead>
            <tr>
              <th>Medicine</th>
              <th className="num">Ordered</th>
              {isReceived && <th className="num">Received</th>}
              {isReceived && <th>Batch</th>}
              {isReceived && <th>Expires</th>}
              <th className="num">Unit cost</th>
              <th className="num">Line total</th>
            </tr>
          </thead>
          <tbody>
            {supply.items.map((item) => (
              <tr key={item.id}>
                <td>
                  <Link to={`/medicines/${item.medicineId}`} className="text-brand-700 hover:underline">{item.medicineName}</Link>
                </td>
                <td className="num">{formatNumber(item.orderedQuantity)}</td>
                {isReceived && <td className="num">{formatNumber(item.receivedQuantity)}</td>}
                {isReceived && <td>{item.batchNumber ?? '—'}</td>}
                {isReceived && <td>{formatDate(item.expirationDate)}</td>}
                <td className="num">{formatMoney(item.unitCost)}</td>
                <td className="num">{formatMoney(item.lineTotal)}</td>
              </tr>
            ))}
          </tbody>
          <tfoot>
            <tr>
              <td colSpan={isReceived ? 6 : 3} className="px-4 py-3 text-right font-medium text-slate-600">Total</td>
              <td className="px-4 py-3 text-right font-semibold tabular-nums">{formatMoney(supply.totalCost)}</td>
            </tr>
          </tfoot>
        </table>
      </div>

      <ConfirmDialog
        open={confirmCancel}
        title="Cancel supply order"
        message={`Cancel ${supply.referenceNumber}? A cancelled order cannot be received or edited.`}
        confirmLabel="Cancel order"
        danger
        onClose={() => setConfirmCancel(false)}
        onConfirm={async () => {
          await supplyApi.cancel(supply.id);
          toast.success(`Supply ${supply.referenceNumber} cancelled.`);
          reload();
        }}
      />
    </>
  );
}
