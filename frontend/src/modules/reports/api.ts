import { apiClient, cleanParams } from '@/services/apiClient';
import type {
  CategoryStock,
  Dashboard,
  GeneratedReport,
  PeriodStatistics,
  ReportFilter,
  ReportResult,
  ReportType,
  ReportTypeInfo,
} from './types';

export const reportsApi = {
  getTypes: () => apiClient.get<ReportTypeInfo[]>('/reports/types').then((r) => r.data),

  generate: (type: ReportType, filter: ReportFilter) =>
    apiClient.get<ReportResult>(`/reports/${type}`, { params: cleanParams(filter) }).then((r) => r.data),

  /** Downloads the CSV file the API builds for the same report and filters. */
  downloadCsv: async (type: ReportType, filter: ReportFilter) => {
    const response = await apiClient.get<Blob>(`/reports/${type}/csv`, {
      params: cleanParams(filter),
      responseType: 'blob',
    });
    const disposition = String(response.headers['content-disposition'] ?? '');
    const fileName = /filename="?([^";]+)"?/.exec(disposition)?.[1] ?? `${type.toLowerCase()}-report.csv`;

    const url = URL.createObjectURL(response.data);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
  },

  getHistory: (take = 20) =>
    apiClient.get<GeneratedReport[]>('/reports/history', { params: { take } }).then((r) => r.data),
};

export const statisticsApi = {
  getDashboard: () => apiClient.get<Dashboard>('/statistics/dashboard').then((r) => r.data),

  getMonthly: (year: number) =>
    apiClient.get<PeriodStatistics[]>('/statistics/monthly', { params: { year } }).then((r) => r.data),

  getYearly: () => apiClient.get<PeriodStatistics[]>('/statistics/yearly').then((r) => r.data),

  getStockByCategory: () => apiClient.get<CategoryStock[]>('/statistics/stock-by-category').then((r) => r.data),
};
