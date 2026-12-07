import { Badge, type BadgeTone } from '@/components/Badge';
import type { SupplyStatus } from '../types';

const tones: Record<SupplyStatus, BadgeTone> = {
  Ordered: 'amber',
  Received: 'green',
  Cancelled: 'gray',
};

export function SupplyStatusBadge({ status }: { status: SupplyStatus }) {
  return <Badge tone={tones[status]}>{status}</Badge>;
}
