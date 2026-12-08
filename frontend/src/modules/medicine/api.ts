import { apiClient, cleanParams } from '@/services/apiClient';
import type { DeleteResult, PagedResult } from '@/types/common';
import type { Category, Medicine, MedicineQuery, SaveCategoryRequest, SaveMedicineRequest } from './types';

export const medicineApi = {
  search: (query: MedicineQuery) =>
    apiClient.get<PagedResult<Medicine>>('/medicines', { params: cleanParams(query) }).then((r) => r.data),

  /** All active medicines, for pickers in other modules (supply orders, batches, dispensing). */
  listActive: async () => {
    const all: Medicine[] = [];
    for (let page = 1; ; page++) {
      const { data } = await apiClient.get<PagedResult<Medicine>>('/medicines', {
        params: { isActive: true, pageSize: 100, page },
      });
      all.push(...data.items);
      if (page >= data.totalPages) return all;
    }
  },

  getById: (id: number) => apiClient.get<Medicine>(`/medicines/${id}`).then((r) => r.data),

  create: (request: SaveMedicineRequest) => apiClient.post<Medicine>('/medicines', request).then((r) => r.data),

  update: (id: number, request: SaveMedicineRequest) =>
    apiClient.put<Medicine>(`/medicines/${id}`, request).then((r) => r.data),

  remove: (id: number) => apiClient.delete<DeleteResult>(`/medicines/${id}`).then((r) => r.data),
};

export const categoryApi = {
  getAll: () => apiClient.get<Category[]>('/categories').then((r) => r.data),

  create: (request: SaveCategoryRequest) => apiClient.post<Category>('/categories', request).then((r) => r.data),

  update: (id: number, request: SaveCategoryRequest) =>
    apiClient.put<Category>(`/categories/${id}`, request).then((r) => r.data),

  remove: (id: number) => apiClient.delete(`/categories/${id}`),
};
