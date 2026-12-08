import type { DateOnlyString } from '@/types/common';

export type BatchStatus = 'Active' | 'Depleted' | 'Expired' | 'Removed';
export type MovementType = 'Receipt' | 'Dispense' | 'Adjustment' | 'ExpiredRemoval';
export type NotificationType = 'LowStock' | 'ExpiringSoon' | 'Expired';
export type NotificationSeverity = 'Info' | 'Warning' | 'Critical';

export const BATCH_STATUSES: BatchStatus[] = ['Active', 'Depleted', 'Expired', 'Removed'];
export const MOVEMENT_TYPES: MovementType[] = ['Receipt', 'Dispense', 'Adjustment', 'ExpiredRemoval'];

export interface StockOverviewItem {
  medicineId: number;
  medicineName: string;
  categoryId: number;
  categoryName: string;
  availableQuantity: number;
  minimumStockLevel: number;
  isLowStock: boolean;
  activeBatchCount: number;
  expiredQuantity: number;
  nearestExpiration: DateOnlyString | null;
  storageLocation: string | null;
}

export interface Batch {
  id: number;
  medicineId: number;
  medicineName: string;
  batchNumber: string;
  expirationDate: DateOnlyString;
  quantityReceived: number;
  quantityOnHand: number;
  unitCost: number;
  receivedDate: string;
  status: BatchStatus;
  daysUntilExpiration: number;
  isAvailable: boolean;
  isExpired: boolean;
  supplyItemId: number | null;
}

export interface MedicineStock {
  medicineId: number;
  medicineName: string;
  categoryName: string;
  isActive: boolean;
  availableQuantity: number;
  minimumStockLevel: number;
  isLowStock: boolean;
  expiredQuantity: number;
  storageLocation: string | null;
  batches: Batch[];
}

export interface InventoryQuery {
  search?: string;
  categoryId?: number | '';
  lowStockOnly?: boolean;
}

export interface BatchQuery {
  medicineId?: number | '';
  status?: BatchStatus | '';
  search?: string;
}

export interface CreateBatchRequest {
  medicineId: number;
  batchNumber: string;
  expirationDate: DateOnlyString;
  quantity: number;
  unitCost: number;
  reason: string;
}

export interface AdjustBatchRequest {
  newQuantity: number;
  reason: string;
}

export interface StockSettingsRequest {
  minimumStockLevel: number;
  storageLocation: string;
}

export interface DispenseRequest {
  medicineId: number;
  quantity: number;
  reason: string;
}

export interface DispenseResult {
  medicineId: number;
  medicineName: string;
  quantityDispensed: number;
  remainingAvailable: number;
  allocations: { batchId: number; batchNumber: string; expirationDate: DateOnlyString; quantity: number }[];
}

export interface StockMovement {
  id: number;
  medicineId: number;
  medicineName: string;
  batchId: number;
  batchNumber: string;
  movementType: MovementType;
  quantityChange: number;
  reason: string | null;
  performedBy: string;
  occurredAt: string;
}

export interface MovementQuery {
  medicineId?: number | '';
  type?: MovementType | '';
  from?: DateOnlyString;
  to?: DateOnlyString;
  page?: number;
  pageSize?: number;
}

export interface ExpirationCheckResult {
  newlyExpiredBatches: number;
  expiringSoonBatches: number;
  lowStockMedicines: number;
  checkedAt: string;
}

export interface Notification {
  id: number;
  type: NotificationType;
  severity: NotificationSeverity;
  title: string;
  message: string;
  medicineId: number | null;
  batchId: number | null;
  isRead: boolean;
  createdAt: string;
}
