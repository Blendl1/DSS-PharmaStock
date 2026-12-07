import type { DateOnlyString } from '@/types/common';

export type SupplyStatus = 'Ordered' | 'Received' | 'Cancelled';

export interface Supplier {
  id: number;
  name: string;
  contactPerson: string | null;
  email: string | null;
  phone: string | null;
  address: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface SaveSupplierRequest {
  name: string;
  contactPerson: string;
  email: string;
  phone: string;
  address: string;
  isActive: boolean;
}

export interface SupplyListItem {
  id: number;
  referenceNumber: string;
  supplierId: number;
  supplierName: string;
  status: SupplyStatus;
  orderDate: string;
  expectedDeliveryDate: DateOnlyString | null;
  receivedDate: string | null;
  itemCount: number;
  totalQuantity: number;
  totalCost: number;
}

export interface SupplyItem {
  id: number;
  medicineId: number;
  medicineName: string;
  orderedQuantity: number;
  receivedQuantity: number | null;
  unitCost: number;
  lineTotal: number;
  batchNumber: string | null;
  expirationDate: DateOnlyString | null;
}

export interface Supply {
  id: number;
  referenceNumber: string;
  supplierId: number;
  supplierName: string;
  status: SupplyStatus;
  orderDate: string;
  expectedDeliveryDate: DateOnlyString | null;
  receivedDate: string | null;
  notes: string | null;
  createdBy: string;
  receivedBy: string | null;
  totalCost: number;
  items: SupplyItem[];
}

export interface SupplyItemRequest {
  medicineId: number;
  quantity: number;
  unitCost: number;
}

export interface SaveSupplyRequest {
  supplierId: number;
  orderDate?: string;
  expectedDeliveryDate?: DateOnlyString | null;
  notes: string;
  items: SupplyItemRequest[];
}

export interface ReceiveSupplyItemRequest {
  supplyItemId: number;
  receivedQuantity: number;
  batchNumber: string;
  expirationDate: DateOnlyString | null;
}

export interface ReceiveSupplyRequest {
  receivedDate?: string;
  items: ReceiveSupplyItemRequest[];
}

export interface SupplyQuery {
  search?: string;
  supplierId?: number | '';
  status?: SupplyStatus | '';
  medicineId?: number | '';
  from?: DateOnlyString;
  to?: DateOnlyString;
  page?: number;
  pageSize?: number;
}
