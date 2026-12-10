import { Link } from 'react-router-dom';
import { Archive, SlidersHorizontal } from 'lucide-react';
import { formatDate, formatMoney, formatNumber } from '@/shared/format';
import { BatchStatusBadge } from './BatchStatusBadge';
import type { Batch } from '../types';

interface BatchTableProps {
  batches: Batch[];
  showMedicine?: boolean;
  onAdjust?: (batch: Batch) => void;
  onRemoveExpired?: (batch: Batch) => void;
}

export function BatchTable({ batches, showMedicine = true, onAdjust, onRemoveExpired }: BatchTableProps) {
  const hasActions = !!onAdjust || !!onRemoveExpired;

  return (
    <div className="overflow-x-auto">
      <table className="table">
        <thead>
          <tr>
            {showMedicine && <th>Medicine</th>}
            <th>Batch</th>
            <th>Expires</th>
            <th className="num">Received</th>
            <th className="num">On hand</th>
            <th className="num">Unit cost</th>
            <th>Received on</th>
            <th>Status</th>
            {hasActions && <th />}
          </tr>
        </thead>
        <tbody>
          {batches.map((b) => {
            const open = b.status === 'Active' || b.status === 'Expired';
            return (
              <tr key={b.id}>
                {showMedicine && (
                  <td>
                    <Link to={`/inventory/${b.medicineId}`} className="font-medium text-brand-700 hover:underline">{b.medicineName}</Link>
                  </td>
                )}
                <td className="font-medium">{b.batchNumber}</td>
                <td>{formatDate(b.expirationDate)}</td>
                <td className="num">{formatNumber(b.quantityReceived)}</td>
                <td className="num">{formatNumber(b.quantityOnHand)}</td>
                <td className="num">{formatMoney(b.unitCost)}</td>
                <td>{formatDate(b.receivedDate)}</td>
                <td><BatchStatusBadge batch={b} /></td>
                {hasActions && (
                  <td className="text-right">
                    {onAdjust && open && !b.isExpired && (
                      <button type="button" className="btn-ghost btn-sm" title="Adjust quantity" onClick={() => onAdjust(b)}>
                        <SlidersHorizontal className="h-4 w-4" />
                      </button>
                    )}
                    {onRemoveExpired && open && b.isExpired && b.quantityOnHand > 0 && (
                      <button type="button" className="btn-ghost btn-sm text-red-600" title="Remove expired stock" onClick={() => onRemoveExpired(b)}>
                        <Archive className="h-4 w-4" /> Remove
                      </button>
                    )}
                  </td>
                )}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
