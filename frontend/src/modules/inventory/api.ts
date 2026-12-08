import { apiClient, cleanParams } from '@/services/apiClient';
import type { PagedResult } from '@/types/common';
import type {
  AdjustBatchRequest,
  Batch,
  BatchQuery,
  CreateBatchRequest,
  DispenseRequest,
  DispenseResult,
  ExpirationCheckResult,
  InventoryQuery,
  MedicineStock,
  MovementQuery,
  Notification,
  StockMovement,
  StockOverviewItem,
  StockSettingsRequest,
} from './types';

export const inventoryApi = {
  getOverview: (query: InventoryQuery) =>
    apiClient.get<StockOverviewItem[]>('/inventory', { params: cleanParams(query) }).then((r) => r.data),

  getMedicineStock: (medicineId: number) =>
    apiClient.get<MedicineStock>(`/inventory/${medicineId}`).then((r) => r.data),

  updateSettings: (medicineId: number, request: StockSettingsRequest) =>
    apiClient.put<MedicineStock>(`/inventory/${medicineId}/settings`, request).then((r) => r.data),

  dispense: (request: DispenseRequest) =>
    apiClient.post<DispenseResult>('/inventory/dispense', request).then((r) => r.data),

  getMovements: (query: MovementQuery) =>
    apiClient
      .get<PagedResult<StockMovement>>('/inventory/movements', { params: cleanParams(query) })
      .then((r) => r.data),
};

export const batchApi = {
  search: (query: BatchQuery) =>
    apiClient.get<Batch[]>('/batches', { params: cleanParams(query) }).then((r) => r.data),

  create: (request: CreateBatchRequest) => apiClient.post<Batch>('/batches', request).then((r) => r.data),

  adjust: (id: number, request: AdjustBatchRequest) =>
    apiClient.post<Batch>(`/batches/${id}/adjust`, request).then((r) => r.data),

  removeExpired: (id: number, reason = '') =>
    apiClient.post<Batch>(`/batches/${id}/remove-expired`, { reason }).then((r) => r.data),
};

export const expirationApi = {
  getExpiring: (days: number) =>
    apiClient.get<Batch[]>('/expiration/expiring', { params: { days } }).then((r) => r.data),

  getExpired: () => apiClient.get<Batch[]>('/expiration/expired').then((r) => r.data),

  runCheck: () => apiClient.post<ExpirationCheckResult>('/expiration/check').then((r) => r.data),

  removeAll: () =>
    apiClient.post<{ removedBatches: number }>('/expiration/remove-all').then((r) => r.data.removedBatches),
};

export const notificationApi = {
  getAll: (unreadOnly = false, take = 50) =>
    apiClient.get<Notification[]>('/notifications', { params: { unreadOnly, take } }).then((r) => r.data),

  getUnreadCount: () =>
    apiClient.get<{ count: number }>('/notifications/unread-count').then((r) => r.data.count),

  markRead: (id: number) => apiClient.post(`/notifications/${id}/read`),

  markAllRead: () => apiClient.post<{ updated: number }>('/notifications/read-all').then((r) => r.data.updated),
};
