import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { Download, FileText, Play, Printer } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage } from '@/shared/errors';
import { formatDate, formatDateTime, formatMoney, formatNumber, humanize, todayIso } from '@/shared/format';
import { categoryApi } from '@/modules/medicine/api';
import { supplierApi } from '@/modules/supply/api';
import { reportsApi } from '../api';
import type { ReportColumn, ReportFilter, ReportResult, ReportType } from '../types';

function formatCell(value: string | number | null, column: ReportColumn): string {
  if (value === null || value === undefined || value === '') return '—';
  switch (column.format) {
    case 'number':
      return formatNumber(Number(value));
    case 'currency':
      return formatMoney(Number(value));
    case 'date':
      return formatDate(String(value));
    default:
      return String(value);
  }
}

export function ReportsPage() {
  const { type } = useParams<{ type?: ReportType }>();
  const navigate = useNavigate();
  const toast = useToast();

  const types = useAsync(() => reportsApi.getTypes(), []);
  const history = useAsync(() => reportsApi.getHistory(10), []);
  const { data: categories } = useAsync(() => categoryApi.getAll(), []);
  const { data: suppliers } = useAsync(() => supplierApi.getAll('', true), []);

  const [filter, setFilter] = useState<ReportFilter>({ from: todayIso(-30), to: todayIso(), daysAhead: 30 });
  const [result, setResult] = useState<ReportResult | null>(null);
  const [running, setRunning] = useState(false);
  const [downloading, setDownloading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const info = types.data?.find((t) => t.type === type);

  useEffect(() => {
    setResult(null);
    setError(null);
  }, [type]);

  // Only send the filters the selected report understands.
  const activeFilter = (): ReportFilter => ({
    from: info?.usesDateRange ? filter.from : undefined,
    to: info?.usesDateRange ? filter.to : undefined,
    categoryId: info?.usesCategory ? filter.categoryId : undefined,
    supplierId: info?.usesSupplier ? filter.supplierId : undefined,
    daysAhead: info?.usesDaysAhead ? filter.daysAhead : undefined,
  });

  const validationError = (): string | null => {
    if (info?.usesDateRange && filter.from && filter.to && filter.from > filter.to) return 'The start date must be before the end date.';
    if (info?.usesDaysAhead && !(filter.daysAhead && filter.daysAhead >= 1 && filter.daysAhead <= 365)) return 'Days ahead must be between 1 and 365.';
    return null;
  };

  const generate = async () => {
    if (!type) return;
    const invalid = validationError();
    if (invalid) return setError(invalid);
    setRunning(true);
    setError(null);
    try {
      setResult(await reportsApi.generate(type, activeFilter()));
      history.reload();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setRunning(false);
    }
  };

  const downloadCsv = async () => {
    if (!type) return;
    const invalid = validationError();
    if (invalid) return setError(invalid);
    setDownloading(true);
    try {
      await reportsApi.downloadCsv(type, activeFilter());
      history.reload();
    } catch (err) {
      toast.error(getErrorMessage(err));
    } finally {
      setDownloading(false);
    }
  };

  if (types.loading) return <LoadingState />;
  if (types.error) return <ErrorState message={types.error} onRetry={types.reload} />;

  return (
    <>
      <PageHeader title="Reports" subtitle="Generate a report from live data, then view, print or export it as CSV." />

      <div className="grid gap-6 lg:grid-cols-4">
        <aside className="space-y-2 print:hidden lg:col-span-1">
          {types.data?.map((t) => (
            <button
              key={t.type}
              type="button"
              onClick={() => navigate(`/reports/${t.type}`)}
              className={`card block w-full p-4 text-left transition hover:border-brand-300 ${t.type === type ? 'border-brand-500 ring-1 ring-brand-500' : ''}`}
            >
              <p className="font-medium text-slate-900">{t.title}</p>
              <p className="mt-0.5 text-xs text-slate-500">{t.description}</p>
            </button>
          ))}
        </aside>

        <div className="space-y-6 lg:col-span-3">
          {!info ? (
            <div className="card">
              <EmptyState icon={FileText} title="Choose a report" message="Pick a report type on the left to set its filters and generate it." />
            </div>
          ) : (
            <>
              <section className="card p-5 print:hidden">
                <h2 className="mb-3 font-semibold text-slate-900">{info.title}</h2>
                <div className="flex flex-wrap items-end gap-3">
                  {info.usesDateRange && (
                    <>
                      <div>
                        <label className="label" htmlFor="r-from">From</label>
                        <input id="r-from" type="date" className="input" value={filter.from ?? ''} onChange={(e) => setFilter((f) => ({ ...f, from: e.target.value || undefined }))} />
                      </div>
                      <div>
                        <label className="label" htmlFor="r-to">To</label>
                        <input id="r-to" type="date" className="input" value={filter.to ?? ''} onChange={(e) => setFilter((f) => ({ ...f, to: e.target.value || undefined }))} />
                      </div>
                    </>
                  )}
                  {info.usesDaysAhead && (
                    <div>
                      <label className="label" htmlFor="r-days">Days ahead</label>
                      <input id="r-days" type="number" min={1} max={365} className="input w-28" value={filter.daysAhead ?? ''} onChange={(e) => setFilter((f) => ({ ...f, daysAhead: e.target.valueAsNumber }))} />
                    </div>
                  )}
                  {info.usesCategory && (
                    <div>
                      <label className="label" htmlFor="r-cat">Category</label>
                      <select id="r-cat" className="input" value={filter.categoryId ?? ''} onChange={(e) => setFilter((f) => ({ ...f, categoryId: e.target.value ? Number(e.target.value) : '' }))}>
                        <option value="">All categories</option>
                        {categories?.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
                      </select>
                    </div>
                  )}
                  {info.usesSupplier && (
                    <div>
                      <label className="label" htmlFor="r-sup">Supplier</label>
                      <select id="r-sup" className="input" value={filter.supplierId ?? ''} onChange={(e) => setFilter((f) => ({ ...f, supplierId: e.target.value ? Number(e.target.value) : '' }))}>
                        <option value="">All suppliers</option>
                        {suppliers?.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
                      </select>
                    </div>
                  )}
                  <div className="flex gap-2">
                    <button type="button" className="btn-primary" onClick={generate} disabled={running}>
                      <Play className="h-4 w-4" /> {running ? 'Generating…' : 'Generate'}
                    </button>
                    <button type="button" className="btn-secondary" onClick={downloadCsv} disabled={downloading}>
                      <Download className="h-4 w-4" /> {downloading ? 'Exporting…' : 'Export CSV'}
                    </button>
                  </div>
                </div>
                {error && <p className="mt-3 text-sm text-red-600" role="alert">{error}</p>}
              </section>

              {running && !result && <LoadingState />}

              {result && (
                <section className="card">
                  <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-200 px-5 py-4">
                    <div>
                      <h2 className="text-lg font-semibold text-slate-900">{result.title}</h2>
                      <p className="text-sm text-slate-500">{result.filterDescription} · generated {formatDateTime(result.generatedAt)}</p>
                    </div>
                    <button type="button" className="btn-secondary btn-sm print:hidden" onClick={() => window.print()} title="Print or save as PDF">
                      <Printer className="h-4 w-4" /> Print / PDF
                    </button>
                  </div>

                  {result.summary.length > 0 && (
                    <dl className="grid grid-cols-2 gap-px border-b border-slate-200 bg-slate-200 sm:grid-cols-4">
                      {result.summary.map((s) => (
                        <div key={s.label} className="bg-white px-5 py-3">
                          <dt className="text-xs text-slate-500">{s.label}</dt>
                          <dd className="text-lg font-semibold tabular-nums text-slate-900">{s.value}</dd>
                        </div>
                      ))}
                    </dl>
                  )}

                  {result.rows.length === 0 ? (
                    <EmptyState title="No rows" message="Nothing matches these filters." />
                  ) : (
                    <div className="overflow-x-auto">
                      <table className="table">
                        <thead>
                          <tr>
                            {result.columns.map((c) => (
                              <th key={c.key} className={c.format === 'number' || c.format === 'currency' ? 'num' : ''}>{c.header}</th>
                            ))}
                          </tr>
                        </thead>
                        <tbody>
                          {result.rows.map((row, i) => (
                            <tr key={i}>
                              {result.columns.map((c) => (
                                <td key={c.key} className={c.format === 'number' || c.format === 'currency' ? 'num' : ''}>{formatCell(row[c.key], c)}</td>
                              ))}
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  )}
                </section>
              )}
            </>
          )}

          <section className="card print:hidden">
            <h2 className="border-b border-slate-200 px-5 py-3.5 font-semibold text-slate-900">Recently generated</h2>
            {history.data && history.data.length > 0 ? (
              <div className="overflow-x-auto">
                <table className="table">
                  <thead>
                    <tr>
                      <th>Report</th>
                      <th>Filters</th>
                      <th>Format</th>
                      <th className="num">Rows</th>
                      <th>By</th>
                      <th>When</th>
                    </tr>
                  </thead>
                  <tbody>
                    {history.data.map((h) => (
                      <tr key={h.id}>
                        <td><Link to={`/reports/${h.reportType}`} className="text-brand-700 hover:underline">{humanize(h.reportType)}</Link></td>
                        <td className="max-w-xs truncate" title={h.parameters ?? undefined}>{h.parameters ?? '—'}</td>
                        <td>{h.format}</td>
                        <td className="num">{h.rowCount}</td>
                        <td>{h.generatedBy}</td>
                        <td>{formatDateTime(h.generatedAt)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            ) : (
              <p className="p-5 text-sm text-slate-500">No reports generated yet.</p>
            )}
          </section>
        </div>
      </div>
    </>
  );
}
