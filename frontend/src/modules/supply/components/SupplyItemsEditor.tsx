import { Plus, Trash2 } from 'lucide-react';
import { formatMoney } from '@/shared/format';
import type { Medicine } from '@/modules/medicine/types';
import type { SupplyItemRequest } from '../types';

interface SupplyItemsEditorProps {
  items: SupplyItemRequest[];
  medicines: Medicine[];
  errors: Record<string, string>;
  onChange: (items: SupplyItemRequest[]) => void;
}

export function SupplyItemsEditor({ items, medicines, errors, onChange }: SupplyItemsEditorProps) {
  const update = (index: number, patch: Partial<SupplyItemRequest>) =>
    onChange(items.map((item, i) => (i === index ? { ...item, ...patch } : item)));

  const total = items.reduce((sum, i) => sum + (i.quantity || 0) * (i.unitCost || 0), 0);

  return (
    <div>
      <div className="overflow-x-auto rounded-lg border border-slate-200">
        <table className="table">
          <thead>
            <tr>
              <th className="w-1/2">Medicine</th>
              <th>Quantity</th>
              <th>Unit cost</th>
              <th className="num">Line total</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {items.map((item, index) => {
              const err = (field: string) => errors[`items[${index}].${field}`];
              return (
                <tr key={index} className="align-top">
                  <td>
                    <select
                      className={err('medicineId') ? 'input input-error' : 'input'}
                      value={item.medicineId || ''}
                      aria-label={`Medicine on line ${index + 1}`}
                      onChange={(e) => {
                        const medicine = medicines.find((m) => m.id === Number(e.target.value));
                        update(index, { medicineId: Number(e.target.value), unitCost: item.unitCost || medicine?.unitPrice || 0 });
                      }}
                    >
                      <option value="">Choose a medicine…</option>
                      {medicines.map((m) => (
                        <option key={m.id} value={m.id} disabled={items.some((other, i) => i !== index && other.medicineId === m.id)}>
                          {m.name} {m.strength} — {m.manufacturer}
                        </option>
                      ))}
                    </select>
                    {err('medicineId') && <p className="mt-1 text-xs text-red-600">{err('medicineId')}</p>}
                  </td>
                  <td>
                    <input
                      type="number"
                      min={1}
                      aria-label={`Quantity on line ${index + 1}`}
                      className={err('quantity') ? 'input input-error w-24' : 'input w-24'}
                      value={Number.isNaN(item.quantity) ? '' : item.quantity}
                      onChange={(e) => update(index, { quantity: e.target.valueAsNumber })}
                    />
                    {err('quantity') && <p className="mt-1 text-xs text-red-600">{err('quantity')}</p>}
                  </td>
                  <td>
                    <input
                      type="number"
                      min={0}
                      step="0.01"
                      aria-label={`Unit cost on line ${index + 1}`}
                      className={err('unitCost') ? 'input input-error w-28' : 'input w-28'}
                      value={Number.isNaN(item.unitCost) ? '' : item.unitCost}
                      onChange={(e) => update(index, { unitCost: e.target.valueAsNumber })}
                    />
                    {err('unitCost') && <p className="mt-1 text-xs text-red-600">{err('unitCost')}</p>}
                  </td>
                  <td className="num pt-5">{formatMoney((item.quantity || 0) * (item.unitCost || 0))}</td>
                  <td className="text-right">
                    <button
                      type="button"
                      className="btn-ghost btn-sm text-red-600"
                      title="Remove line"
                      disabled={items.length === 1}
                      onClick={() => onChange(items.filter((_, i) => i !== index))}
                    >
                      <Trash2 className="h-4 w-4" />
                    </button>
                  </td>
                </tr>
              );
            })}
          </tbody>
          <tfoot>
            <tr>
              <td colSpan={3} className="px-4 py-3">
                <button type="button" className="btn-secondary btn-sm" onClick={() => onChange([...items, { medicineId: 0, quantity: 1, unitCost: 0 }])}>
                  <Plus className="h-4 w-4" /> Add line
                </button>
              </td>
              <td className="px-4 py-3 text-right font-semibold tabular-nums">{formatMoney(total)}</td>
              <td />
            </tr>
          </tfoot>
        </table>
      </div>
      {errors.items && <p className="mt-1 text-xs text-red-600">{errors.items}</p>}
    </div>
  );
}
