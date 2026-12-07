import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { supplierApi } from '../api';
import type { SaveSupplierRequest, Supplier } from '../types';

interface SupplierFormModalProps {
  supplier: Supplier | null;
  onClose: () => void;
  onSaved: (supplier: Supplier) => void;
}

export function SupplierFormModal({ supplier, onClose, onSaved }: SupplierFormModalProps) {
  const toast = useToast();
  const [form, setForm] = useState<SaveSupplierRequest>({
    name: supplier?.name ?? '',
    contactPerson: supplier?.contactPerson ?? '',
    email: supplier?.email ?? '',
    phone: supplier?.phone ?? '',
    address: supplier?.address ?? '',
    isActive: supplier?.isActive ?? true,
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const set = <K extends keyof SaveSupplierRequest>(key: K, value: SaveSupplierRequest[K]) =>
    setForm((f) => ({ ...f, [key]: value }));

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local: Record<string, string> = {};
    if (!form.name.trim()) local.name = 'Name is required.';
    if (form.email && !/^\S+@\S+\.\S+$/.test(form.email)) local.email = 'Enter a valid email address.';
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      const saved = supplier ? await supplierApi.update(supplier.id, form) : await supplierApi.create(form);
      toast.success(`Supplier "${saved.name}" saved.`);
      onSaved(saved);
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
      size="lg"
      title={supplier ? 'Edit supplier' : 'Add supplier'}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
          <button type="submit" form="supplier-form" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Save'}
          </button>
        </>
      }
    >
      <form id="supplier-form" onSubmit={submit} noValidate className="grid gap-3 sm:grid-cols-2">
        <Field label="Company name" htmlFor="s-name" error={errors.name} required className="sm:col-span-2">
          <input id="s-name" className={inputClass(errors.name)} value={form.name} onChange={(e) => set('name', e.target.value)} autoFocus />
        </Field>
        <Field label="Contact person" htmlFor="s-contact" error={errors.contactPerson}>
          <input id="s-contact" className="input" value={form.contactPerson} onChange={(e) => set('contactPerson', e.target.value)} />
        </Field>
        <Field label="Phone" htmlFor="s-phone" error={errors.phone}>
          <input id="s-phone" className="input" value={form.phone} onChange={(e) => set('phone', e.target.value)} />
        </Field>
        <Field label="Email" htmlFor="s-email" error={errors.email} className="sm:col-span-2">
          <input id="s-email" type="email" className={inputClass(errors.email)} value={form.email} onChange={(e) => set('email', e.target.value)} />
        </Field>
        <Field label="Address" htmlFor="s-address" error={errors.address} className="sm:col-span-2">
          <input id="s-address" className="input" value={form.address} onChange={(e) => set('address', e.target.value)} />
        </Field>
        <label className="flex items-center gap-2 text-sm sm:col-span-2">
          <input type="checkbox" className="h-4 w-4 accent-brand-600" checked={form.isActive} onChange={(e) => set('isActive', e.target.checked)} />
          Active (new orders can be placed with this supplier)
        </label>
      </form>
    </Modal>
  );
}
