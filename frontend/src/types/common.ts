export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface DeleteResult {
  deleted: boolean;
  deactivated: boolean;
  message: string;
}

/** Date without time, as sent by the API for DateOnly fields: "2026-12-31". */
export type DateOnlyString = string;
