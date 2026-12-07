import { apiClient, cleanParams } from '@/services/apiClient';
import type { DeleteResult, PagedResult } from '@/types/common';
import type {
  ReceiveSupplyRequest,
  SaveSupplierRequest,
  SaveSupplyRequest,
  Supplier,
  Supply,
  SupplyListItem,
  SupplyQuery,
} from './types';

export const supplierApi = {
  getAll: (search = '', includeInactive = false) =>
    apiClient.get<Supplier[]>('/suppliers', { params: cleanParams({ search, includeInactive }) }).then((r) => r.data),

  getById: (id: number) => apiClient.get<Supplier>(`/suppliers/${id}`).then((r) => r.data),

  create: (request: SaveSupplierRequest) => apiClient.post<Supplier>('/suppliers', request).then((r) => r.data),

  update: (id: number, request: SaveSupplierRequest) =>
    apiClient.put<Supplier>(`/suppliers/${id}`, request).then((r) => r.data),

  remove: (id: number) => apiClient.delete<DeleteResult>(`/suppliers/${id}`).then((r) => r.data),
};

export const supplyApi = {
  search: (query: SupplyQuery) =>
    apiClient.get<PagedResult<SupplyListItem>>('/supplies', { params: cleanParams(query) }).then((r) => r.data),

  getById: (id: number) => apiClient.get<Supply>(`/supplies/${id}`).then((r) => r.data),

  create: (request: SaveSupplyRequest) => apiClient.post<Supply>('/supplies', request).then((r) => r.data),

  update: (id: number, request: SaveSupplyRequest) =>
    apiClient.put<Supply>(`/supplies/${id}`, request).then((r) => r.data),

  cancel: (id: number) => apiClient.post<Supply>(`/supplies/${id}/cancel`).then((r) => r.data),

  receive: (id: number, request: ReceiveSupplyRequest) =>
    apiClient.post<Supply>(`/supplies/${id}/receive`, request).then((r) => r.data),
};
