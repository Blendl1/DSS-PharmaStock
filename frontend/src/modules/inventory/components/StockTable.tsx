import { Link } from 'react-router-dom';
import { Badge } from '@/components/Badge';
import { formatDate, formatNumber } from '@/shared/format';
import type { StockOverviewItem } from '../types';

export function StockTable({ items }: { items: StockOverviewItem[] }) {
  return (
    <div className="overflow-x-auto">
      <table className="table">
        <thead>
          <tr>
            <th>Medicine</th>
            <th>Category</th>
            <th className="num">Available</th>
            <th className="num">Minimum</th>
            <th className="num">Batches</th>
            <th>Nearest expiry</th>
            <th className="num">Expired units</th>
            <th>Location</th>
            <th>Status</th>
          </tr>
        </thead>
        <tbody>
          {items.map((i) => (
            <tr key={i.medicineId}>
              <td>
                <Link to={`/inventory/${i.medicineId}`} className="font-medium text-brand-700 hover:underline">{i.medicineName}</Link>
              </td>
              <td>{i.categoryName}</td>
              <td className={`num font-semibold ${i.isLowStock ? 'text-red-600' : ''}`}>{formatNumber(i.availableQuantity)}</td>
              <td className="num">{formatNumber(i.minimumStockLevel)}</td>
              <td className="num">{i.activeBatchCount}</td>
              <td>{formatDate(i.nearestExpiration)}</td>
              <td className="num">{i.expiredQuantity > 0 ? <span className="text-red-600">{formatNumber(i.expiredQuantity)}</span> : '0'}</td>
              <td>{i.storageLocation ?? '—'}</td>
              <td>
                {i.availableQuantity === 0 ? <Badge tone="red">Out of stock</Badge> : i.isLowStock ? <Badge tone="amber">Low stock</Badge> : <Badge tone="green">In stock</Badge>}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
