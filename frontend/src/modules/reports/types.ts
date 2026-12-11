import type { DateOnlyString } from '@/types/common';
import type { SupplyStatus } from '@/modules/supply/types';

export type ReportType = 'Inventory' | 'LowStock' | 'ExpirationWarning' | 'Expired' | 'Supply';

export type ReportColumnFormat = 'text' | 'number' | 'currency' | 'date';

export interface ReportColumn {
  key: string;
  header: string;
  format: ReportColumnFormat;
}

export interface ReportResult {
  type: ReportType;
  title: string;
  filterDescription: string;
  generatedAt: string;
  columns: ReportColumn[];
  rows: Record<string, string | number | null>[];
  summary: { label: string; value: string }[];
}

export interface ReportFilter {
  from?: DateOnlyString;
  to?: DateOnlyString;
  categoryId?: number | '';
  supplierId?: number | '';
  daysAhead?: number;
}

export interface ReportTypeInfo {
  type: ReportType;
  title: string;
  description: string;
  usesDateRange: boolean;
  usesCategory: boolean;
  usesSupplier: boolean;
  usesDaysAhead: boolean;
}

export interface GeneratedReport {
  id: number;
  reportType: ReportType;
  title: string;
  parameters: string | null;
  rowCount: number;
  format: string;
  generatedBy: string;
  generatedAt: string;
}

export interface Dashboard {
  totalMedicines: number;
  totalAvailableStock: number;
  totalStockValue: number;
  lowStockCount: number;
  expiringSoonCount: number;
  expiredBatchCount: number;
  pendingSupplies: number;
  expirationWarningDays: number;
  recentSupplies: {
    id: number;
    referenceNumber: string;
    supplierName: string;
    status: SupplyStatus;
    date: string;
    itemCount: number;
    totalCost: number;
  }[];
  lowStockItems: { medicineId: number; medicineName: string; availableQuantity: number; minimumStockLevel: number }[];
  expiringItems: {
    batchId: number;
    medicineId: number;
    medicineName: string;
    batchNumber: string;
    expirationDate: DateOnlyString;
    daysLeft: number;
    quantity: number;
  }[];
}

export interface PeriodStatistics {
  period: number;
  suppliesReceived: number;
  unitsReceived: number;
  supplyCost: number;
  unitsDispensed: number;
  unitsWrittenOff: number;
}

export interface CategoryStock {
  categoryId: number;
  categoryName: string;
  medicineCount: number;
  units: number;
  value: number;
}
