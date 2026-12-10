import { Badge } from '@/components/Badge';
import type { Batch } from '../types';

/** Shows expiry state first: an Active batch past its date is reported as Expired. */
export function BatchStatusBadge({ batch, warningDays = 30 }: { batch: Batch; warningDays?: number }) {
  if (batch.status === 'Removed') return <Badge>Removed</Badge>;
  if (batch.status === 'Depleted') return <Badge>Depleted</Badge>;
  if (batch.isExpired || batch.status === 'Expired') return <Badge tone="red">Expired</Badge>;
  if (batch.daysUntilExpiration <= warningDays) {
    return <Badge tone="amber">Expires in {batch.daysUntilExpiration} d</Badge>;
  }
  return <Badge tone="green">Active</Badge>;
}
