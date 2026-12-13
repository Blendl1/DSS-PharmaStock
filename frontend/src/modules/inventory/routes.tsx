import { Route } from 'react-router-dom';
import { InventoryOverviewPage } from './pages/InventoryOverviewPage';
import { MedicineStockPage } from './pages/MedicineStockPage';
import { BatchesPage } from './pages/BatchesPage';
import { ExpirationPage } from './pages/ExpirationPage';
import { LowStockPage } from './pages/LowStockPage';
import { MovementHistoryPage } from './pages/MovementHistoryPage';
import { NotificationsPage } from './pages/NotificationsPage';

export const inventoryRoutes = (
  <>
    <Route path="/inventory" element={<InventoryOverviewPage />} />
    <Route path="/inventory/:medicineId" element={<MedicineStockPage />} />
    <Route path="/batches" element={<BatchesPage />} />
    <Route path="/expiration" element={<ExpirationPage />} />
    <Route path="/low-stock" element={<LowStockPage />} />
    <Route path="/movements" element={<MovementHistoryPage />} />
    <Route path="/notifications" element={<NotificationsPage />} />
  </>
);
