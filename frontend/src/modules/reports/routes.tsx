import { Route } from 'react-router-dom';
import { ProtectedRoute } from '@/shared/ProtectedRoute';
import { DashboardPage } from './pages/DashboardPage';
import { ReportsPage } from './pages/ReportsPage';
import { StatisticsPage } from './pages/StatisticsPage';

export const reportRoutes = (
  <>
    <Route path="/" element={<DashboardPage />} />
    <Route path="/reports" element={<ProtectedRoute roles={['Admin', 'Pharmacist']}><ReportsPage /></ProtectedRoute>} />
    <Route path="/reports/:type" element={<ProtectedRoute roles={['Admin', 'Pharmacist']}><ReportsPage /></ProtectedRoute>} />
    <Route path="/statistics" element={<StatisticsPage />} />
  </>
);
