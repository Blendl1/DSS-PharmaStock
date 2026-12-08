export const DOSAGE_FORMS = [
  'Tablet',
  'Capsule',
  'Syrup',
  'Suspension',
  'Injection',
  'Cream',
  'Ointment',
  'Drops',
  'Inhaler',
  'Powder',
  'Other',
] as const;

export type DosageForm = (typeof DOSAGE_FORMS)[number];

export interface Medicine {
  id: number;
  name: string;
  activeIngredient: string;
  description: string | null;
  manufacturer: string;
  barcode: string | null;
  dosageForm: DosageForm;
  strength: string;
  unitPrice: number;
  requiresPrescription: boolean;
  isActive: boolean;
  categoryId: number;
  categoryName: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface SaveMedicineRequest {
  name: string;
  activeIngredient: string;
  description: string;
  manufacturer: string;
  barcode: string;
  dosageForm: DosageForm;
  strength: string;
  unitPrice: number;
  requiresPrescription: boolean;
  isActive: boolean;
  categoryId: number;
}

export interface MedicineQuery {
  search?: string;
  categoryId?: number | '';
  isActive?: boolean | '';
  requiresPrescription?: boolean | '';
  dosageForm?: DosageForm | '';
  page?: number;
  pageSize?: number;
}

export interface Category {
  id: number;
  name: string;
  description: string | null;
  medicineCount: number;
}

export interface SaveCategoryRequest {
  name: string;
  description: string;
}
