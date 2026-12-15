import { Route } from 'react-router-dom';
import { ProtectedRoute } from '@/shared/ProtectedRoute';
import { SupplierListPage } from './pages/SupplierListPage';
import { SupplierDetailsPage } from './pages/SupplierDetailsPage';
import { SupplyListPage } from './pages/SupplyListPage';
import { SupplyFormPage } from './pages/SupplyFormPage';
import { SupplyDetailsPage } from './pages/SupplyDetailsPage';
import { ReceiveSupplyPage } from './pages/ReceiveSupplyPage';
import { SupplyHistoryPage } from './pages/SupplyHistoryPage';

const managers = ['Admin', 'Pharmacist'] as const;

export const supplyRoutes = (
  <>
    <Route path="/suppliers" element={<SupplierListPage />} />
    <Route path="/suppliers/:id" element={<SupplierDetailsPage />} />
    <Route path="/supplies" element={<SupplyListPage />} />
    <Route path="/supplies/history" element={<SupplyHistoryPage />} />
    <Route path="/supplies/new" element={<ProtectedRoute roles={[...managers]}><SupplyFormPage /></ProtectedRoute>} />
    <Route path="/supplies/:id" element={<SupplyDetailsPage />} />
    <Route path="/supplies/:id/edit" element={<ProtectedRoute roles={[...managers]}><SupplyFormPage /></ProtectedRoute>} />
    <Route path="/supplies/:id/receive" element={<ProtectedRoute roles={[...managers]}><ReceiveSupplyPage /></ProtectedRoute>} />
  </>
);
