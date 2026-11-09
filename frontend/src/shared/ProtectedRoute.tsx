import type { ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { ShieldAlert } from 'lucide-react';
import { useAuth } from '@/hooks/useAuth';
import { EmptyState } from '@/components/EmptyState';
import type { Role } from '@/types/auth';

interface ProtectedRouteProps {
  children: ReactNode;
  roles?: Role[];
}

export function ProtectedRoute({ children, roles }: ProtectedRouteProps) {
  const { isAuthenticated, hasRole } = useAuth();
  const location = useLocation();

  if (!isAuthenticated) return <Navigate to="/login" replace state={{ from: location.pathname }} />;

  if (roles && !hasRole(...roles)) {
    return (
      <EmptyState
        icon={ShieldAlert}
        title="No access"
        message="Your role does not allow you to open this page. Ask an administrator if you need access."
      />
    );
  }

  return <>{children}</>;
}
