import axios from 'axios';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export function getErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    if (!error.response) return 'Cannot reach the server. Check that the API is running.';
    const problem = error.response.data as ProblemDetails | undefined;
    const firstFieldError = problem?.errors ? Object.values(problem.errors).flat()[0] : undefined;
    return problem?.detail ?? firstFieldError ?? problem?.title ?? `Request failed (${error.response.status}).`;
  }
  return error instanceof Error ? error.message : 'Something went wrong.';
}

/**
 * Field errors from a 400 response, keyed in camelCase so they match form field names.
 * "Items[0].BatchNumber" becomes "items[0].batchNumber".
 */
export function getFieldErrors(error: unknown): Record<string, string> {
  if (!axios.isAxiosError(error) || error.response?.status !== 400) return {};
  const errors = (error.response.data as ProblemDetails | undefined)?.errors ?? {};
  return Object.fromEntries(
    Object.entries(errors).map(([key, messages]) => [toCamelPath(key), messages[0]]),
  );
}

function toCamelPath(path: string): string {
  return path
    .replace(/^\$\./, '')
    .split('.')
    .map((part) => part.charAt(0).toLowerCase() + part.slice(1))
    .join('.');
}
