import { useState, type FormEvent } from 'react';
import { Modal } from '@/components/Modal';
import { Field, inputClass } from '@/components/FormField';
import { useToast } from '@/components/Toast';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { categoryApi } from '../api';
import type { Category } from '../types';

interface CategoryFormModalProps {
  category: Category | null;
  onClose: () => void;
  onSaved: () => void;
}

export function CategoryFormModal({ category, onClose, onSaved }: CategoryFormModalProps) {
  const toast = useToast();
  const [name, setName] = useState(category?.name ?? '');
  const [description, setDescription] = useState(category?.description ?? '');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    if (!name.trim()) {
      setErrors({ name: 'Name is required.' });
      return;
    }
    setSaving(true);
    try {
      const request = { name, description };
      if (category) await categoryApi.update(category.id, request);
      else await categoryApi.create(request);
      toast.success(`Category "${name.trim()}" saved.`);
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
      title={category ? 'Edit category' : 'Add category'}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn-secondary" onClick={onClose}>Cancel</button>
          <button type="submit" form="category-form" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Save'}
          </button>
        </>
      }
    >
      <form id="category-form" onSubmit={submit} className="space-y-3" noValidate>
        <Field label="Name" htmlFor="cat-name" error={errors.name} required>
          <input id="cat-name" className={inputClass(errors.name)} value={name} onChange={(e) => setName(e.target.value)} autoFocus />
        </Field>
        <Field label="Description" htmlFor="cat-desc" error={errors.description}>
          <textarea id="cat-desc" rows={3} className="input" value={description} onChange={(e) => setDescription(e.target.value)} />
        </Field>
      </form>
    </Modal>
  );
}
