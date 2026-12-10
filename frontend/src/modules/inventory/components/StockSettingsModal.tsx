import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { inventoryApi } from '../api';
import type { MedicineStock } from '../types';

interface StockSettingsModalProps {
  stock: MedicineStock;
  onClose: () => void;
  onSaved: () => void;
}

export function StockSettingsModal({ stock, onClose, onSaved }: StockSettingsModalProps) {
  const toast = useToast();
  const [minimum, setMinimum] = useState(stock.minimumStockLevel);
  const [location, setLocation] = useState(stock.storageLocation ?? '');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!(minimum >= 0)) return setErrors({ minimumStockLevel: 'Enter 0 or more.' });

    setSaving(true);
    try {
      await inventoryApi.updateSettings(stock.medicineId, { minimumStockLevel: minimum, storageLocation: location.trim() });
      toast.success('Stock settings saved.');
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
      title={`Stock settings — ${stock.medicineName}`}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
          <button type="submit" form="settings-form" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Save'}
          </button>
        </>
      }
    >
      <form id="settings-form" onSubmit={submit} className="space-y-3" noValidate>
        <Field label="Minimum stock level" htmlFor="s-min" error={errors.minimumStockLevel} required
          hint="A low-stock alert is raised when available units fall below this level.">
          <input id="s-min" type="number" min={0} className={inputClass(errors.minimumStockLevel)} value={Number.isNaN(minimum) ? '' : minimum} onChange={(e) => setMinimum(e.target.valueAsNumber)} autoFocus />
        </Field>
        <Field label="Storage location" htmlFor="s-loc" error={errors.storageLocation} hint='For example "Shelf B3" or "Fridge 1".'>
          <input id="s-loc" className="input" maxLength={50} value={location} onChange={(e) => setLocation(e.target.value)} />
        </Field>
      </form>
    </Modal>
  );
}
