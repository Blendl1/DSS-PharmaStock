import { Link, Route, Routes } from 'react-router-dom';
import { AppLayout } from '@/layouts/AppLayout';
import { ProtectedRoute } from '@/shared/ProtectedRoute';
import { EmptyState } from '@/components/EmptyState';
import { LoginPage } from '@/auth/LoginPage';
import { UsersPage } from '@/auth/UsersPage';
import { medicineRoutes } from '@/modules/medicine/routes';
import { supplyRoutes } from '@/modules/supply/routes';
import { inventoryRoutes } from '@/modules/inventory/routes';
import { reportRoutes } from '@/modules/reports/routes';

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />

      <Route
        element={
          <ProtectedRoute>
            <AppLayout />
          </ProtectedRoute>
        }
      >
        {reportRoutes}
        {medicineRoutes}
        {supplyRoutes}
        {inventoryRoutes}
        <Route
          path="/users"
          element={
            <ProtectedRoute roles={['Admin']}>
              <UsersPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="*"
          element={
            <EmptyState
              title="Page not found"
              message="The address does not match any page."
              action={<Link to="/" className="btn-primary">Go to dashboard</Link>}
            />
          }
        />
      </Route>
    </Routes>
  );
}
