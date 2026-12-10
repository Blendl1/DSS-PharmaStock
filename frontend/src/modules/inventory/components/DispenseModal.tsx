import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { formatDate } from '@/shared/format';
import { inventoryApi } from '../api';
import type { DispenseResult } from '../types';

interface DispenseModalProps {
  medicineId: number;
  medicineName: string;
  available: number;
  onClose: () => void;
  onDone: () => void;
}

/** Takes stock out using FEFO: the batches that expire first are used first. */
export function DispenseModal({ medicineId, medicineName, available, onClose, onDone }: DispenseModalProps) {
  const toast = useToast();
  const [quantity, setQuantity] = useState(1);
  const [reason, setReason] = useState('');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);
  const [result, setResult] = useState<DispenseResult | null>(null);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!(quantity >= 1)) return setErrors({ quantity: 'Enter at least 1.' });
    if (quantity > available) return setErrors({ quantity: `Only ${available} units are available.` });

    setSaving(true);
    try {
      const res = await inventoryApi.dispense({ medicineId, quantity, reason });
      setResult(res);
      toast.success(`${res.quantityDispensed} units of ${res.medicineName} dispensed.`);
      onDone();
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
      title={`Dispense ${medicineName}`}
      onClose={onClose}
      footer={
        result ? (
          <button type="button" className="btn-primary" onClick={onClose}>Done</button>
        ) : (
          <>
            <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
            <button type="submit" form="dispense-form" className="btn-primary" disabled={saving || available === 0}>
              {saving ? 'Dispensing…' : 'Dispense'}
            </button>
          </>
        )
      }
    >
      {result ? (
        <div className="space-y-3 text-sm">
          <p>Taken from these batches (earliest expiry first):</p>
          <ul className="divide-y divide-slate-100 rounded-lg border border-slate-200">
            {result.allocations.map((a) => (
              <li key={a.batchId} className="flex justify-between px-3 py-2">
                <span className="font-medium">{a.batchNumber} <span className="font-normal text-slate-500">exp. {formatDate(a.expirationDate)}</span></span>
                <span className="tabular-nums">{a.quantity}</span>
              </li>
            ))}
          </ul>
          <p className="text-slate-600">Remaining available stock: <span className="font-semibold">{result.remainingAvailable}</span></p>
        </div>
      ) : (
        <form id="dispense-form" onSubmit={submit} className="space-y-3" noValidate>
          <p className="text-sm text-slate-600">Available: <span className="font-semibold">{available}</span> units. Expired batches are never dispensed.</p>
          <Field label="Quantity" htmlFor="d-qty" error={errors.quantity} required>
            <input id="d-qty" type="number" min={1} max={available} className={inputClass(errors.quantity)} value={Number.isNaN(quantity) ? '' : quantity} onChange={(e) => setQuantity(e.target.valueAsNumber)} autoFocus />
          </Field>
          <Field label="Reason" htmlFor="d-reason" error={errors.reason} hint="For example a prescription number.">
            <input id="d-reason" className="input" maxLength={250} value={reason} onChange={(e) => setReason(e.target.value)} />
          </Field>
        </form>
      )}
    </Modal>
  );
}
