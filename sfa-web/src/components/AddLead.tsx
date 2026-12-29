import { useState } from 'react';
import { createLead } from '../api';
import type { Lead } from '../types';

function AddLead({ onAdded }: { onAdded: (lead: Lead) => void }) {
  const [company, setCompany] = useState('');
  const [contactName, setContactName] = useState('');
  const [email, setEmail] = useState('');
  const [value, setValue] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  async function handleSubmit() {
    setError('');
    setSaving(true);
    try {
      const lead = await createLead({
        company,
        contactName,
        email: email === '' ? null : email,
        value: Number(value),
      });
      onAdded(lead);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the lead.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <form
      className="add-lead"
      onSubmit={(event) => {
        event.preventDefault();
        handleSubmit();
      }}
    >
      <label>
        Company
        <input required maxLength={200} value={company}
          onChange={(event) => setCompany(event.target.value)} />
      </label>
      <label>
        Contact name
        <input required maxLength={100} value={contactName}
          onChange={(event) => setContactName(event.target.value)} />
      </label>
      <label>
        Email (optional)
        <input type="email" value={email}
          onChange={(event) => setEmail(event.target.value)} />
      </label>
      <label>
        Value
        <input type="number" required min={0} max={1000000000} step="any" value={value}
          onChange={(event) => setValue(event.target.value)} />
      </label>
      <button disabled={saving}>{saving ? 'Saving...' : 'Save lead'}</button>
      {error && <p className="error">{error}</p>}
    </form>
  );
}

export default AddLead;