import { useState } from 'react';
import { Link } from 'react-router-dom';
import { AlertOctagon, AlertTriangle, Bell, CheckCheck, Info } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { EmptyState } from '@/components/EmptyState';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage } from '@/shared/errors';
import { formatDateTime } from '@/shared/format';
import { notificationApi } from '../api';
import type { Notification, NotificationSeverity } from '../types';

const severityStyle: Record<NotificationSeverity, { icon: typeof Info; className: string }> = {
  Info: { icon: Info, className: 'text-sky-600 bg-sky-50' },
  Warning: { icon: AlertTriangle, className: 'text-amber-600 bg-amber-50' },
  Critical: { icon: AlertOctagon, className: 'text-red-600 bg-red-50' },
};

export function NotificationsPage() {
  const toast = useToast();
  const [unreadOnly, setUnreadOnly] = useState(false);
  const { data, loading, error, reload } = useAsync(() => notificationApi.getAll(unreadOnly, 100), [unreadOnly]);

  const markRead = async (n: Notification) => {
    try {
      await notificationApi.markRead(n.id);
      reload();
    } catch (err) {
      toast.error(getErrorMessage(err));
    }
  };

  const markAll = async () => {
    try {
      const updated = await notificationApi.markAllRead();
      toast.success(`${updated} notifications marked as read.`);
      reload();
    } catch (err) {
      toast.error(getErrorMessage(err));
    }
  };

  return (
    <>
      <PageHeader
        title="Notifications"
        subtitle="Alerts raised automatically for low stock, batches expiring soon and expired batches."
        actions={
          <button type="button" className="btn-secondary" onClick={markAll} disabled={!data?.some((n) => !n.isRead)}>
            <CheckCheck className="h-4 w-4" /> Mark all as read
          </button>
        }
      />

      <div className="mb-4 flex gap-1">
        <button type="button" className={!unreadOnly ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'} onClick={() => setUnreadOnly(false)}>All</button>
        <button type="button" className={unreadOnly ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'} onClick={() => setUnreadOnly(true)}>Unread</button>
      </div>

      <div className="card">
        {loading && !data ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : data?.length === 0 ? (
          <EmptyState icon={Bell} title="No notifications" message="You're all caught up." />
        ) : (
          <ul className="divide-y divide-slate-100">
            {data?.map((n) => {
              const { icon: Icon, className } = severityStyle[n.severity];
              return (
                <li key={n.id} className={`flex gap-4 px-5 py-4 ${n.isRead ? 'opacity-60' : ''}`}>
                  <span className={`mt-0.5 flex h-9 w-9 shrink-0 items-center justify-center rounded-full ${className}`}>
                    <Icon className="h-4 w-4" />
                  </span>
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-baseline justify-between gap-2">
                      <p className="font-medium text-slate-900">{n.title}</p>
                      <time className="text-xs text-slate-500">{formatDateTime(n.createdAt)}</time>
                    </div>
                    <p className="mt-0.5 text-sm text-slate-600">{n.message}</p>
                    <div className="mt-2 flex gap-3 text-sm">
                      {n.medicineId && (
                        <Link to={`/inventory/${n.medicineId}`} className="text-brand-700 hover:underline">View stock</Link>
                      )}
                      {!n.isRead && (
                        <button type="button" className="text-slate-500 hover:text-slate-800" onClick={() => markRead(n)}>Mark as read</button>
                      )}
                    </div>
                  </div>
                </li>
              );
            })}
          </ul>
        )}
      </div>
    </>
  );
}
