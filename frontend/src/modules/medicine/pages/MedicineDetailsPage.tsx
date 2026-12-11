import type { ReactNode } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Boxes, Pencil } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Badge } from '@/components/Badge';
import { ErrorState, LoadingState } from '@/components/States';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { formatDate, formatDateTime, formatMoney, formatNumber } from '@/shared/format';
import { inventoryApi } from '@/modules/inventory/api';
import { BatchStatusBadge } from '@/modules/inventory/components/BatchStatusBadge';
import { medicineApi } from '../api';

export function MedicineDetailsPage() {
  const { id } = useParams();
  const medicineId = Number(id);
  const { canManage } = useAuth();

  const medicine = useAsync(() => medicineApi.getById(medicineId), [medicineId]);
  // Stock comes from the Inventory module, not from the catalog.
  const stock = useAsync(() => inventoryApi.getMedicineStock(medicineId), [medicineId]);

  if (medicine.loading) return <LoadingState />;
  if (medicine.error || !medicine.data) return <ErrorState message={medicine.error ?? 'Medicine not found.'} onRetry={medicine.reload} />;

  const m = medicine.data;
  const details: [string, ReactNode][] = [
    ['Active ingredient', m.activeIngredient],
    ['Manufacturer', m.manufacturer],
    ['Category', m.categoryName],
    ['Dosage form', m.dosageForm],
    ['Barcode', m.barcode ?? '—'],
    ['Retail price', formatMoney(m.unitPrice)],
    ['Added', formatDateTime(m.createdAt)],
    ['Last changed', formatDateTime(m.updatedAt)],
  ];

  return (
    <>
      <PageHeader
        title={`${m.name} ${m.strength}`}
        subtitle={
          <span className="space-x-1">
            {m.requiresPrescription ? <Badge tone="blue">Prescription</Badge> : <Badge>Over the counter</Badge>}
            {m.isActive ? <Badge tone="green">Active</Badge> : <Badge>Inactive</Badge>}
          </span>
        }
        backTo="/medicines"
        actions={
          canManage && (
            <Link to={`/medicines/${m.id}/edit`} className="btn-secondary">
              <Pencil className="h-4 w-4" /> Edit
            </Link>
          )
        }
      />

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="card p-5 lg:col-span-1">
          <h2 className="mb-3 font-semibold text-slate-900">Details</h2>
          <dl className="space-y-2.5 text-sm">
            {details.map(([label, value]) => (
              <div key={label} className="flex justify-between gap-4">
                <dt className="text-slate-500">{label}</dt>
                <dd className="text-right font-medium text-slate-800">{value}</dd>
              </div>
            ))}
          </dl>
          {m.description && <p className="mt-4 border-t border-slate-100 pt-3 text-sm text-slate-600">{m.description}</p>}
        </div>

        <div className="card lg:col-span-2">
          <div className="flex items-center justify-between border-b border-slate-200 px-5 py-3.5">
            <h2 className="font-semibold text-slate-900">Stock</h2>
            <Link to={`/inventory/${m.id}`} className="btn-ghost btn-sm">
              <Boxes className="h-4 w-4" /> Manage stock
            </Link>
          </div>
          {stock.loading ? (
            <LoadingState />
          ) : stock.error || !stock.data ? (
            <ErrorState message={stock.error ?? 'Stock information is not available.'} onRetry={stock.reload} />
          ) : (
            <>
              <div className="grid grid-cols-3 divide-x divide-slate-100 border-b border-slate-100 text-center">
                <div className="p-4">
                  <p className="text-xs text-slate-500">Available</p>
                  <p className={`text-xl font-semibold ${stock.data.isLowStock ? 'text-red-600' : 'text-slate-900'}`}>{formatNumber(stock.data.availableQuantity)}</p>
                </div>
                <div className="p-4">
                  <p className="text-xs text-slate-500">Minimum level</p>
                  <p className="text-xl font-semibold text-slate-900">{formatNumber(stock.data.minimumStockLevel)}</p>
                </div>
                <div className="p-4">
                  <p className="text-xs text-slate-500">Expired, on shelf</p>
                  <p className="text-xl font-semibold text-slate-900">{formatNumber(stock.data.expiredQuantity)}</p>
                </div>
              </div>
              {stock.data.batches.length === 0 ? (
                <p className="p-5 text-sm text-slate-500">No batches have been received for this medicine yet.</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="table">
                    <thead>
                      <tr>
                        <th>Batch</th>
                        <th>Expires</th>
                        <th className="num">On hand</th>
                        <th>Status</th>
                      </tr>
                    </thead>
                    <tbody>
                      {stock.data.batches.map((b) => (
                        <tr key={b.id}>
                          <td className="font-medium">{b.batchNumber}</td>
                          <td>{formatDate(b.expirationDate)}</td>
                          <td className="num">{formatNumber(b.quantityOnHand)}</td>
                          <td><BatchStatusBadge batch={b} /></td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </>
          )}
        </div>
      </div>
    </>
  );
}
