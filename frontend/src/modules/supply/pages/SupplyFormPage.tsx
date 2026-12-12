import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { PageHeader } from '@/components/PageHeader';
import { Field, inputClass } from '@/components/FormField';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { medicineApi } from '@/modules/medicine/api';
import { supplierApi, supplyApi } from '../api';
import { SupplyItemsEditor } from '../components/SupplyItemsEditor';
import type { SaveSupplyRequest } from '../types';

function validate(form: SaveSupplyRequest): Record<string, string> {
  const errors: Record<string, string> = {};
  if (!form.supplierId) errors.supplierId = 'Please choose a supplier.';
  if (form.items.length === 0) errors.items = 'Add at least one medicine.';
  form.items.forEach((item, i) => {
    if (!item.medicineId) errors[`items[${i}].medicineId`] = 'Choose a medicine.';
    if (!(item.quantity >= 1)) errors[`items[${i}].quantity`] = 'At least 1.';
    if (!(item.unitCost >= 0)) errors[`items[${i}].unitCost`] = 'Cannot be negative.';
  });
  return errors;
}

export function SupplyFormPage() {
  const { id } = useParams();
  const isEdit = !!id;
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const toast = useToast();

  const [form, setForm] = useState<SaveSupplyRequest>({
    supplierId: Number(searchParams.get('supplierId')) || 0,
    expectedDeliveryDate: null,
    notes: '',
    items: [{ medicineId: 0, quantity: 1, unitCost: 0 }],
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const { data: suppliers } = useAsync(() => supplierApi.getAll(), []);
  // Medicines come from the Medicine Catalog module.
  const { data: medicines } = useAsync(() => medicineApi.listActive(), []);
  const existing = useAsync(() => (isEdit ? supplyApi.getById(Number(id)) : Promise.resolve(null)), [id]);

  useEffect(() => {
    const s = existing.data;
    if (s) {
      setForm({
        supplierId: s.supplierId,
        expectedDeliveryDate: s.expectedDeliveryDate,
        notes: s.notes ?? '',
        items: s.items.map((i) => ({ medicineId: i.medicineId, quantity: i.orderedQuantity, unitCost: i.unitCost })),
      });
    }
  }, [existing.data]);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local = validate(form);
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      const request = { ...form, expectedDeliveryDate: form.expectedDeliveryDate || null };
      const saved = isEdit ? await supplyApi.update(Number(id), request) : await supplyApi.create(request);
      toast.success(`Supply ${saved.referenceNumber} ${isEdit ? 'updated' : 'created'}.`);
      navigate(`/supplies/${saved.id}`);
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  if (isEdit && existing.loading) return <LoadingState />;
  if (existing.error) return <ErrorState message={existing.error} />;
  if (existing.data && existing.data.status !== 'Ordered') {
    return <ErrorState message={`Supply ${existing.data.referenceNumber} is ${existing.data.status} and can no longer be edited.`} />;
  }

  // Keep a supplier that was deactivated after the order was placed selectable when editing.
  const supplierOptions = suppliers ?? [];
  const showCurrentSupplier = existing.data && !supplierOptions.some((s) => s.id === existing.data!.supplierId);

  return (
    <>
      <PageHeader
        title={isEdit ? `Edit supply ${existing.data?.referenceNumber ?? ''}` : 'New supply order'}
        subtitle="Stock is added to inventory only when the delivery is received."
        backTo={isEdit ? `/supplies/${id}` : '/supplies'}
      />

      <form onSubmit={submit} noValidate className="card space-y-5 p-6">
        <div className="grid gap-4 md:grid-cols-3">
          <Field label="Supplier" htmlFor="supplier" error={errors.supplierId} required>
            <select id="supplier" className={inputClass(errors.supplierId)} value={form.supplierId || ''} onChange={(e) => setForm((f) => ({ ...f, supplierId: Number(e.target.value) }))}>
              <option value="">Choose a supplier…</option>
              {showCurrentSupplier && <option value={existing.data!.supplierId}>{existing.data!.supplierName} (inactive)</option>}
              {supplierOptions.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </Field>
          <Field label="Expected delivery" htmlFor="expected" error={errors.expectedDeliveryDate}>
            <input id="expected" type="date" className="input" value={form.expectedDeliveryDate ?? ''} onChange={(e) => setForm((f) => ({ ...f, expectedDeliveryDate: e.target.value || null }))} />
          </Field>
          <Field label="Notes" htmlFor="notes" error={errors.notes}>
            <input id="notes" className="input" value={form.notes} maxLength={500} onChange={(e) => setForm((f) => ({ ...f, notes: e.target.value }))} />
          </Field>
        </div>

        <div>
          <h2 className="mb-2 text-sm font-semibold text-slate-700">Items</h2>
          <SupplyItemsEditor items={form.items} medicines={medicines ?? []} errors={errors} onChange={(items) => setForm((f) => ({ ...f, items }))} />
        </div>

        <div className="flex justify-end gap-2 border-t border-slate-200 pt-4">
          <button type="button" className="btn-secondary" onClick={() => navigate(-1)}>Cancel</button>
          <button type="submit" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : isEdit ? 'Save changes' : 'Create order'}
          </button>
        </div>
      </form>
    </>
  );
}
