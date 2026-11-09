import { useState, type FormEvent } from 'react';
import { Trash2, UserPlus } from 'lucide-react';
import { PageHeader } from '@/components/PageHeader';
import { Modal } from '@/components/Modal';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { Field, inputClass } from '@/components/FormField';
import { Badge } from '@/components/Badge';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { useAuth } from '@/hooks/useAuth';
import { authService } from '@/services/authService';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { ROLES, type CreateUserRequest, type User } from '@/types/auth';

const emptyForm: CreateUserRequest = { userName: '', email: '', fullName: '', password: '', role: 'Employee' };

export function UsersPage() {
  const { user: currentUser } = useAuth();
  const toast = useToast();
  const { data: users, loading, error, reload } = useAsync(() => authService.getUsers(), []);

  const [formOpen, setFormOpen] = useState(false);
  const [form, setForm] = useState<CreateUserRequest>(emptyForm);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);
  const [toDelete, setToDelete] = useState<User | null>(null);

  const set = (field: keyof CreateUserRequest, value: string) => setForm((f) => ({ ...f, [field]: value }));

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local: Record<string, string> = {};
    if (form.userName.trim().length < 3) local.userName = 'At least 3 characters.';
    if (!/^\S+@\S+\.\S+$/.test(form.email)) local.email = 'Enter a valid email address.';
    if (!form.fullName.trim()) local.fullName = 'Full name is required.';
    if (form.password.length < 8) local.password = 'At least 8 characters, with upper and lower case letters, a digit and a symbol.';
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      await authService.createUser(form);
      toast.success(`User ${form.userName} created.`);
      setFormOpen(false);
      setForm(emptyForm);
      reload();
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <PageHeader
        title="Users"
        subtitle="Accounts that can sign in to PharmaStock and their roles."
        actions={
          <button type="button" className="btn-primary" onClick={() => { setErrors({}); setFormOpen(true); }}>
            <UserPlus className="h-4 w-4" /> New user
          </button>
        }
      />

      <div className="card overflow-x-auto">
        {loading ? (
          <LoadingState />
        ) : error ? (
          <ErrorState message={error} onRetry={reload} />
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>User name</th>
                <th>Full name</th>
                <th>Email</th>
                <th>Role</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {users?.map((u) => (
                <tr key={u.id}>
                  <td className="font-medium">{u.userName}</td>
                  <td>{u.fullName}</td>
                  <td>{u.email}</td>
                  <td>
                    <Badge tone={u.role === 'Admin' ? 'teal' : u.role === 'Pharmacist' ? 'blue' : 'gray'}>{u.role}</Badge>
                  </td>
                  <td className="text-right">
                    {u.id !== currentUser?.id && (
                      <button type="button" className="btn-ghost btn-sm text-red-600" onClick={() => setToDelete(u)}>
                        <Trash2 className="h-4 w-4" /> Delete
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      <Modal
        open={formOpen}
        title="New user"
        onClose={() => setFormOpen(false)}
        footer={
          <>
            <button type="button" className="btn-secondary" onClick={() => setFormOpen(false)}>Cancel</button>
            <button type="submit" form="user-form" className="btn-primary" disabled={saving}>
              {saving ? 'Saving…' : 'Create user'}
            </button>
          </>
        }
      >
        <form id="user-form" onSubmit={submit} className="space-y-3" noValidate>
          <Field label="User name" htmlFor="u-name" error={errors.userName} required>
            <input id="u-name" className={inputClass(errors.userName)} value={form.userName} onChange={(e) => set('userName', e.target.value)} />
          </Field>
          <Field label="Full name" htmlFor="u-full" error={errors.fullName} required>
            <input id="u-full" className={inputClass(errors.fullName)} value={form.fullName} onChange={(e) => set('fullName', e.target.value)} />
          </Field>
          <Field label="Email" htmlFor="u-email" error={errors.email} required>
            <input id="u-email" type="email" className={inputClass(errors.email)} value={form.email} onChange={(e) => set('email', e.target.value)} />
          </Field>
          <Field label="Password" htmlFor="u-pass" error={errors.password ?? errors.identity} required>
            <input id="u-pass" type="password" autoComplete="new-password" className={inputClass(errors.password)} value={form.password} onChange={(e) => set('password', e.target.value)} />
          </Field>
          <Field label="Role" htmlFor="u-role" required>
            <select id="u-role" className="input" value={form.role} onChange={(e) => set('role', e.target.value)}>
              {ROLES.map((r) => <option key={r}>{r}</option>)}
            </select>
          </Field>
        </form>
      </Modal>

      <ConfirmDialog
        open={!!toDelete}
        title="Delete user"
        message={`Delete the account "${toDelete?.userName}"? The person will no longer be able to sign in.`}
        confirmLabel="Delete"
        danger
        onClose={() => setToDelete(null)}
        onConfirm={async () => {
          await authService.deleteUser(toDelete!.id);
          toast.success('User deleted.');
          reload();
        }}
      />
    </>
  );
}
