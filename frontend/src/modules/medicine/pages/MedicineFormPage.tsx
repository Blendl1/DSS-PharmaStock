import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { PageHeader } from '@/components/PageHeader';
import { Field, inputClass } from '@/components/FormField';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { categoryApi, medicineApi } from '../api';
import { DOSAGE_FORMS, type SaveMedicineRequest } from '../types';

const emptyForm: SaveMedicineRequest = {
  name: '',
  activeIngredient: '',
  description: '',
  manufacturer: '',
  barcode: '',
  dosageForm: 'Tablet',
  strength: '',
  unitPrice: 0,
  requiresPrescription: false,
  isActive: true,
  categoryId: 0,
};

function validate(form: SaveMedicineRequest): Record<string, string> {
  const errors: Record<string, string> = {};
  if (!form.name.trim()) errors.name = 'Name is required.';
  if (!form.activeIngredient.trim()) errors.activeIngredient = 'Active ingredient is required.';
  if (!form.manufacturer.trim()) errors.manufacturer = 'Manufacturer is required.';
  if (!form.strength.trim()) errors.strength = 'Strength is required, for example "500 mg".';
  if (!form.categoryId) errors.categoryId = 'Please choose a category.';
  if (Number.isNaN(form.unitPrice) || form.unitPrice < 0) errors.unitPrice = 'Price cannot be negative.';
  return errors;
}

export function MedicineFormPage() {
  const { id } = useParams();
  const isEdit = !!id;
  const navigate = useNavigate();
  const toast = useToast();

  const [form, setForm] = useState<SaveMedicineRequest>(emptyForm);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const { data: categories } = useAsync(() => categoryApi.getAll(), []);
  const existing = useAsync(() => (isEdit ? medicineApi.getById(Number(id)) : Promise.resolve(null)), [id]);

  useEffect(() => {
    const m = existing.data;
    if (m) {
      setForm({
        name: m.name,
        activeIngredient: m.activeIngredient,
        description: m.description ?? '',
        manufacturer: m.manufacturer,
        barcode: m.barcode ?? '',
        dosageForm: m.dosageForm,
        strength: m.strength,
        unitPrice: m.unitPrice,
        requiresPrescription: m.requiresPrescription,
        isActive: m.isActive,
        categoryId: m.categoryId,
      });
    }
  }, [existing.data]);

  const set = <K extends keyof SaveMedicineRequest>(key: K, value: SaveMedicineRequest[K]) =>
    setForm((f) => ({ ...f, [key]: value }));

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local = validate(form);
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      const saved = isEdit ? await medicineApi.update(Number(id), form) : await medicineApi.create(form);
      toast.success(`${saved.name} ${saved.strength} ${isEdit ? 'updated' : 'added to the catalog'}.`);
      navigate(`/medicines/${saved.id}`);
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  if (isEdit && existing.loading) return <LoadingState />;
  if (existing.error) return <ErrorState message={existing.error} onRetry={existing.reload} />;

  return (
    <>
      <PageHeader title={isEdit ? 'Edit medicine' : 'Add medicine'} backTo={isEdit ? `/medicines/${id}` : '/medicines'} />

      <form onSubmit={submit} noValidate className="card max-w-3xl space-y-5 p-6">
        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Name" htmlFor="name" error={errors.name} required>
            <input id="name" className={inputClass(errors.name)} value={form.name} onChange={(e) => set('name', e.target.value)} />
          </Field>
          <Field label="Strength" htmlFor="strength" error={errors.strength} required hint='For example "500 mg" or "100 mcg/dose".'>
            <input id="strength" className={inputClass(errors.strength)} value={form.strength} onChange={(e) => set('strength', e.target.value)} />
          </Field>
          <Field label="Active ingredient" htmlFor="ingredient" error={errors.activeIngredient} required>
            <input id="ingredient" className={inputClass(errors.activeIngredient)} value={form.activeIngredient} onChange={(e) => set('activeIngredient', e.target.value)} />
          </Field>
          <Field label="Manufacturer" htmlFor="manufacturer" error={errors.manufacturer} required>
            <input id="manufacturer" className={inputClass(errors.manufacturer)} value={form.manufacturer} onChange={(e) => set('manufacturer', e.target.value)} />
          </Field>
          <Field label="Category" htmlFor="category" error={errors.categoryId} required>
            <select id="category" className={inputClass(errors.categoryId)} value={form.categoryId || ''} onChange={(e) => set('categoryId', Number(e.target.value))}>
              <option value="">Choose a category…</option>
              {categories?.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </Field>
          <Field label="Dosage form" htmlFor="form" required>
            <select id="form" className="input" value={form.dosageForm} onChange={(e) => set('dosageForm', e.target.value as SaveMedicineRequest['dosageForm'])}>
              {DOSAGE_FORMS.map((f) => <option key={f}>{f}</option>)}
            </select>
          </Field>
          <Field label="Barcode" htmlFor="barcode" error={errors.barcode} hint="Optional, must be unique.">
            <input id="barcode" className={inputClass(errors.barcode)} value={form.barcode} onChange={(e) => set('barcode', e.target.value)} />
          </Field>
          <Field label="Retail price" htmlFor="price" error={errors.unitPrice} required>
            <input id="price" type="number" min={0} step="0.01" className={inputClass(errors.unitPrice)} value={form.unitPrice} onChange={(e) => set('unitPrice', e.target.valueAsNumber)} />
          </Field>
        </div>

        <Field label="Description" htmlFor="description" error={errors.description}>
          <textarea id="description" rows={3} className={inputClass(errors.description)} value={form.description} onChange={(e) => set('description', e.target.value)} />
        </Field>

        <div className="flex flex-wrap gap-6">
          <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={form.requiresPrescription} onChange={(e) => set('requiresPrescription', e.target.checked)} />
            Requires prescription
          </label>
          <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={form.isActive} onChange={(e) => set('isActive', e.target.checked)} />
            Active (can be ordered and stocked)
          </label>
        </div>

        <div className="flex justify-end gap-2 border-t border-slate-200 pt-4">
          <button type="button" className="btn-secondary" onClick={() => navigate(-1)}>Cancel</button>
          <button type="submit" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : isEdit ? 'Save changes' : 'Add medicine'}
          </button>
        </div>
      </form>
    </>
  );
}
