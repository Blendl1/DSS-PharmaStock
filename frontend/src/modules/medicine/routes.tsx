import { Route } from 'react-router-dom';
import { ProtectedRoute } from '@/shared/ProtectedRoute';
import { MedicineListPage } from './pages/MedicineListPage';
import { MedicineFormPage } from './pages/MedicineFormPage';
import { MedicineDetailsPage } from './pages/MedicineDetailsPage';
import { CategoriesPage } from './pages/CategoriesPage';

const managers = ['Admin', 'Pharmacist'] as const;

export const medicineRoutes = (
  <>
    <Route path="/medicines" element={<MedicineListPage />} />
    <Route path="/medicines/new" element={<ProtectedRoute roles={[...managers]}><MedicineFormPage /></ProtectedRoute>} />
    <Route path="/medicines/:id" element={<MedicineDetailsPage />} />
    <Route path="/medicines/:id/edit" element={<ProtectedRoute roles={[...managers]}><MedicineFormPage /></ProtectedRoute>} />
    <Route path="/categories" element={<CategoriesPage />} />
  </>
);
