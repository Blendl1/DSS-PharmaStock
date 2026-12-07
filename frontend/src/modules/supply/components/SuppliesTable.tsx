import { Link } from 'react-router-dom';
import { formatDate, formatMoney, formatNumber } from '@/shared/format';
import { SupplyStatusBadge } from './SupplyStatusBadge';
import type { SupplyListItem } from '../types';

interface SuppliesTableProps {
  supplies: SupplyListItem[];
  showSupplier?: boolean;
}

export function SuppliesTable({ supplies, showSupplier = true }: SuppliesTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="table">
        <thead>
          <tr>
            <th>Reference</th>
            {showSupplier && <th>Supplier</th>}
            <th>Status</th>
            <th>Ordered</th>
            <th>Expected</th>
            <th>Received</th>
            <th className="num">Items</th>
            <th className="num">Units</th>
            <th className="num">Cost</th>
          </tr>
        </thead>
        <tbody>
          {supplies.map((s) => (
            <tr key={s.id}>
              <td>
                <Link to={`/supplies/${s.id}`} className="font-medium text-brand-700 hover:underline">{s.referenceNumber}</Link>
              </td>
              {showSupplier && <td>{s.supplierName}</td>}
              <td><SupplyStatusBadge status={s.status} /></td>
              <td>{formatDate(s.orderDate)}</td>
              <td>{formatDate(s.expectedDeliveryDate)}</td>
              <td>{formatDate(s.receivedDate)}</td>
              <td className="num">{s.itemCount}</td>
              <td className="num">{formatNumber(s.totalQuantity)}</td>
              <td className="num">{formatMoney(s.totalCost)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
