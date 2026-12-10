import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { batchApi } from '../api';
import type { Batch } from '../types';

interface AdjustBatchModalProps {
  batch: Batch;
  onClose: () => void;
  onSaved: () => void;
}

/** Corrects the counted quantity of a batch, e.g. after a stock take or breakage. */
export function AdjustBatchModal({ batch, onClose, onSaved }: AdjustBatchModalProps) {
  const toast = useToast();
  const [newQuantity, setNewQuantity] = useState(batch.quantityOnHand);
  const [reason, setReason] = useState('');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local: Record<string, string> = {};
    if (!(newQuantity >= 0)) local.newQuantity = 'Enter 0 or more.';
    else if (newQuantity === batch.quantityOnHand) local.newQuantity = 'The quantity has not changed.';
    if (!reason.trim()) local.reason = 'Explain why the quantity changes.';
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      await batchApi.adjust(batch.id, { newQuantity, reason: reason.trim() });
      toast.success(`Batch ${batch.batchNumber} adjusted to ${newQuantity} units.`);
      onSaved();
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const delta = (Number.isNaN(newQuantity) ? 0 : newQuantity) - batch.quantityOnHand;

  return (
    <Modal
      open
      title={`Adjust batch ${batch.batchNumber}`}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
          <button type="submit" form="adjust-form" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Save adjustment'}
          </button>
        </>
      }
    >
      <form id="adjust-form" onSubmit={submit} className="space-y-3" noValidate>
        <p className="text-sm text-slate-600">
          {batch.medicineName} — currently <span className="font-semibold">{batch.quantityOnHand}</span> units on hand.
        </p>
        <Field label="Counted quantity" htmlFor="a-qty" error={errors.newQuantity} required
          hint={delta !== 0 ? `${delta > 0 ? '+' : ''}${delta} units` : undefined}>
          <input id="a-qty" type="number" min={0} className={inputClass(errors.newQuantity)} value={Number.isNaN(newQuantity) ? '' : newQuantity} onChange={(e) => setNewQuantity(e.target.valueAsNumber)} autoFocus />
        </Field>
        <Field label="Reason" htmlFor="a-reason" error={errors.reason} required>
          <input id="a-reason" className={inputClass(errors.reason)} maxLength={250} value={reason} onChange={(e) => setReason(e.target.value)} placeholder="Stock count, damaged packaging…" />
        </Field>
      </form>
    </Modal>
  );
}
