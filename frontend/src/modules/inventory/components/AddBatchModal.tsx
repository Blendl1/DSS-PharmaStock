import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { todayIso } from '@/shared/format';
import { medicineApi } from '@/modules/medicine/api';
import { batchApi } from '../api';
import type { CreateBatchRequest } from '../types';

interface AddBatchModalProps {
  medicineId?: number;
  onClose: () => void;
  onSaved: () => void;
}

/** Manual stock entry, e.g. an opening balance or stock that arrived without a supply order. */
export function AddBatchModal({ medicineId, onClose, onSaved }: AddBatchModalProps) {
  const toast = useToast();
  const { data: medicines } = useAsync(() => (medicineId ? Promise.resolve([]) : medicineApi.listActive()), [medicineId]);
  const [form, setForm] = useState<CreateBatchRequest>({
    medicineId: medicineId ?? 0,
    batchNumber: '',
    expirationDate: '',
    quantity: 1,
    unitCost: 0,
    reason: '',
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const set = <K extends keyof CreateBatchRequest>(key: K, value: CreateBatchRequest[K]) =>
    setForm((f) => ({ ...f, [key]: value }));

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local: Record<string, string> = {};
    if (!form.medicineId) local.medicineId = 'Please choose a medicine.';
    if (!form.batchNumber.trim()) local.batchNumber = 'Batch number is required.';
    if (!form.expirationDate) local.expirationDate = 'Expiration date is required.';
    else if (form.expirationDate <= todayIso()) local.expirationDate = 'Expired stock cannot be added.';
    if (!(form.quantity >= 1)) local.quantity = 'At least 1.';
    if (!(form.unitCost >= 0)) local.unitCost = 'Cannot be negative.';
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      const batch = await batchApi.create({ ...form, batchNumber: form.batchNumber.trim() });
      toast.success(`Batch ${batch.batchNumber} added to stock.`);
      onSaved();
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  return (
    <Modal
      open
      title="Add batch"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
          <button type="submit" form="batch-form" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Add batch'}
          </button>
        </>
      }
    >
      <form id="batch-form" onSubmit={submit} noValidate className="grid gap-3 sm:grid-cols-2">
        {!medicineId && (
          <Field label="Medicine" htmlFor="b-med" error={errors.medicineId} required className="sm:col-span-2">
            <select id="b-med" className={inputClass(errors.medicineId)} value={form.medicineId || ''} onChange={(e) => set('medicineId', Number(e.target.value))}>
              <option value="">Choose a medicine…</option>
              {medicines?.map((m) => <option key={m.id} value={m.id}>{m.name} {m.strength}</option>)}
            </select>
          </Field>
        )}
        <Field label="Batch number" htmlFor="b-num" error={errors.batchNumber} required>
          <input id="b-num" className={inputClass(errors.batchNumber)} maxLength={50} value={form.batchNumber} onChange={(e) => set('batchNumber', e.target.value)} />
        </Field>
        <Field label="Expiration date" htmlFor="b-exp" error={errors.expirationDate} required>
          <input id="b-exp" type="date" min={todayIso(1)} className={inputClass(errors.expirationDate)} value={form.expirationDate} onChange={(e) => set('expirationDate', e.target.value)} />
        </Field>
        <Field label="Quantity" htmlFor="b-qty" error={errors.quantity} required>
          <input id="b-qty" type="number" min={1} className={inputClass(errors.quantity)} value={Number.isNaN(form.quantity) ? '' : form.quantity} onChange={(e) => set('quantity', e.target.valueAsNumber)} />
        </Field>
        <Field label="Unit cost" htmlFor="b-cost" error={errors.unitCost} required>
          <input id="b-cost" type="number" min={0} step="0.01" className={inputClass(errors.unitCost)} value={Number.isNaN(form.unitCost) ? '' : form.unitCost} onChange={(e) => set('unitCost', e.target.valueAsNumber)} />
        </Field>
        <Field label="Reason" htmlFor="b-reason" error={errors.reason} className="sm:col-span-2" hint='For example "Opening stock count".'>
          <input id="b-reason" className="input" maxLength={250} value={form.reason} onChange={(e) => set('reason', e.target.value)} />
        </Field>
      </form>
    </Modal>
  );
}
