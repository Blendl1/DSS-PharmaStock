import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { PageHeader } from '@/components/PageHeader';
import { ErrorState, LoadingState } from '@/components/States';
import { useToast } from '@/components/Toast';
import { useAsync } from '@/hooks/useAsync';
import { getErrorMessage, getFieldErrors } from '@/shared/errors';
import { todayIso } from '@/shared/format';
import { supplyApi } from '../api';
import type { ReceiveSupplyItemRequest } from '../types';

export function ReceiveSupplyPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const toast = useToast();
  const { data: supply, loading, error } = useAsync(() => supplyApi.getById(Number(id)), [id]);

  const [lines, setLines] = useState<ReceiveSupplyItemRequest[]>([]);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (supply) {
      setLines(supply.items.map((i) => ({ supplyItemId: i.id, receivedQuantity: i.orderedQuantity, batchNumber: '', expirationDate: '' })));
    }
  }, [supply]);

  const update = (index: number, patch: Partial<ReceiveSupplyItemRequest>) =>
    setLines((all) => all.map((l, i) => (i === index ? { ...l, ...patch } : l)));

  const validate = () => {
    const local: Record<string, string> = {};
    const today = todayIso();
    lines.forEach((line, i) => {
      const ordered = supply!.items[i].orderedQuantity;
      if (!(line.receivedQuantity >= 0)) local[`items[${i}].receivedQuantity`] = 'Enter 0 or more.';
      else if (line.receivedQuantity > ordered) local[`items[${i}].receivedQuantity`] = `At most ${ordered}.`;
      if (line.receivedQuantity > 0) {
        if (!line.batchNumber.trim()) local[`items[${i}].batchNumber`] = 'Required.';
        if (!line.expirationDate) local[`items[${i}].expirationDate`] = 'Required.';
        else if (line.expirationDate <= today) local[`items[${i}].expirationDate`] = 'Must be after today.';
      }
    });
    if (lines.every((l) => l.receivedQuantity === 0)) local.items = 'Nothing was received. Cancel the order instead.';
    return local;
  };

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    const local = validate();
    setErrors(local);
    if (Object.keys(local).length) return;

    setSaving(true);
    try {
      const request = {
        items: lines.map((l) => ({
          ...l,
          batchNumber: l.receivedQuantity > 0 ? l.batchNumber.trim() : '',
          expirationDate: l.receivedQuantity > 0 ? l.expirationDate : null,
        })),
      };
      await supplyApi.receive(Number(id), request);
      toast.success(`Supply ${supply!.referenceNumber} received. The batches are now in stock.`);
      navigate(`/supplies/${id}`);
    } catch (err) {
      setErrors(getFieldErrors(err));
      toast.error(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <LoadingState />;
  if (error || !supply) return <ErrorState message={error ?? 'Supply not found.'} />;
  if (supply.status !== 'Ordered') return <ErrorState message={`Supply ${supply.referenceNumber} is ${supply.status} and cannot be received.`} />;

  const err = (i: number, field: string) => errors[`items[${i}].${field}`];

  return (
    <>
      <PageHeader
        title={`Receive supply ${supply.referenceNumber}`}
        subtitle={`From ${supply.supplierName}. Enter the batch number and expiration date printed on each delivered product. Use quantity 0 for items that did not arrive.`}
        backTo={`/supplies/${supply.id}`}
      />

      <form onSubmit={submit} noValidate className="card">
        <div className="overflow-x-auto">
          <table className="table">
            <thead>
              <tr>
                <th>Medicine</th>
                <th className="num">Ordered</th>
                <th>Received</th>
                <th>Batch number</th>
                <th>Expiration date</th>
              </tr>
            </thead>
            <tbody>
              {supply.items.map((item, i) => {
                const line = lines[i];
                if (!line) return null;
                return (
                  <tr key={item.id} className="align-top">
                    <td className="pt-5 font-medium">{item.medicineName}</td>
                    <td className="num pt-5">{item.orderedQuantity}</td>
                    <td>
                      <input type="number" min={0} max={item.orderedQuantity} aria-label={`Received quantity of ${item.medicineName}`}
                        className={err(i, 'receivedQuantity') ? 'input input-error w-24' : 'input w-24'}
                        value={Number.isNaN(line.receivedQuantity) ? '' : line.receivedQuantity}
                        onChange={(e) => update(i, { receivedQuantity: e.target.valueAsNumber })} />
                      {err(i, 'receivedQuantity') && <p className="mt-1 text-xs text-red-600">{err(i, 'receivedQuantity')}</p>}
                    </td>
                    <td>
                      <input aria-label={`Batch number of ${item.medicineName}`} disabled={line.receivedQuantity === 0}
                        className={err(i, 'batchNumber') ? 'input input-error w-40' : 'input w-40'}
                        value={line.batchNumber} maxLength={50}
                        onChange={(e) => update(i, { batchNumber: e.target.value })} />
                      {err(i, 'batchNumber') && <p className="mt-1 text-xs text-red-600">{err(i, 'batchNumber')}</p>}
                    </td>
                    <td>
                      <input type="date" aria-label={`Expiration date of ${item.medicineName}`} disabled={line.receivedQuantity === 0} min={todayIso(1)}
                        className={err(i, 'expirationDate') ? 'input input-error w-44' : 'input w-44'}
                        value={line.expirationDate ?? ''}
                        onChange={(e) => update(i, { expirationDate: e.target.value })} />
                      {err(i, 'expirationDate') && <p className="mt-1 text-xs text-red-600">{err(i, 'expirationDate')}</p>}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>

        {errors.items && <p className="px-4 pt-3 text-sm text-red-600">{errors.items}</p>}

        <div className="flex justify-end gap-2 border-t border-slate-200 p-4">
          <button type="button" className="btn-secondary" onClick={() => navigate(-1)}>Cancel</button>
          <button type="submit" className="btn-primary" disabled={saving}>
            {saving ? 'Receiving…' : 'Confirm receipt'}
          </button>
        </div>
      </form>
    </>
  );
}
