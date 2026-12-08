import { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import { Bell } from 'lucide-react';
import { notificationApi } from '../api';

const REFRESH_MS = 60_000;

/** Unread notification counter in the top bar. Refreshes every minute and on navigation. */
export function NotificationBell() {
  const [count, setCount] = useState(0);
  const location = useLocation();

  useEffect(() => {
    let active = true;
    const load = () =>
      notificationApi
        .getUnreadCount()
        .then((c) => active && setCount(c))
        .catch(() => undefined);

    load();
    const timer = setInterval(load, REFRESH_MS);
    return () => {
      active = false;
      clearInterval(timer);
    };
  }, [location.pathname]);

  return (
    <Link to="/notifications" className="btn-ghost relative p-2" aria-label={`Notifications (${count} unread)`}>
      <Bell className="h-5 w-5" />
      {count > 0 && (
        <span className="absolute -right-0.5 -top-0.5 flex h-5 min-w-5 items-center justify-center rounded-full bg-red-600 px-1 text-[11px] font-semibold text-white">
          {count > 99 ? '99+' : count}
        </span>
      )}
    </Link>
  );
}
