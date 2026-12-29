import { useEffect, useState } from 'react';
import { assignLead, getLeads, getReps, updateLead } from '../api';
import AddLead from '../components/AddLead';
import { STAGES } from '../types';
import type { Lead, Rep, Stage, User } from '../types';

// "Rita Rep" becomes "RR"
function initials(name: string) {
  return name.split(' ').map((word) => word[0]).slice(0, 2).join('').toUpperCase();
}

function Pipeline({ user, changes }: { user: User; changes: number }) {
  const [leads, setLeads] = useState<Lead[]>([]);
  const [reps, setReps] = useState<Rep[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [dragged, setDragged] = useState<Lead | null>(null);
  const [overStage, setOverStage] = useState<Stage | null>(null);

  const canAssign = user.role !== 'Rep';

  // Load the leads when the page opens
  useEffect(() => {
    getLeads()
      .then((result) => setLeads(result))
      .catch((e: Error) => setError(e.message))
      .finally(() => setLoading(false));
  }, [changes]);

  // Load the reps, but only for managers and admins
  useEffect(() => {
    if (!canAssign) return;
    getReps()
      .then((result) => setReps(result))
      .catch((e: Error) => setError(e.message));
  }, [canAssign]);

  // Put the updated lead in place of the old one
  function replaceLead(updated: Lead) {
    setLeads((current) => current.map((l) => (l.id === updated.id ? updated : l)));
  }

  async function moveLead(lead: Lead, stage: Stage) {
    setError('');
    try {
      replaceLead(await updateLead({ ...lead, stage }));
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not move the lead.');
    }
  }

  async function changeOwner(lead: Lead, ownerId: number) {
    setError('');
    try {
      replaceLead(await assignLead(lead.id, ownerId));
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not assign the lead.');
    }
  }

  // Runs when a card is dropped on a column
  function dropOn(stage: Stage) {
    if (dragged && dragged.stage !== stage) moveLead(dragged, stage);
    setDragged(null);
    setOverStage(null);
  }

  if (loading) return <p>Loading...</p>;

  return (
    <>
      <div className="title-row">
        <h1>Pipeline</h1>
        <button onClick={() => setShowForm(!showForm)}>
          {showForm ? 'Cancel' : 'Add lead'}
        </button>
      </div>
      {showForm && (
        <AddLead
          onAdded={(lead) => {
            setLeads((current) => [lead, ...current.filter((l) => l.id !== lead.id)]);
            setShowForm(false);
          }}
        />
      )}
      {error && <p className="error">{error}</p>}

      <div className="board">
        {STAGES.map((stage) => {
          const stageLeads = leads.filter((lead) => lead.stage === stage);
          const total = stageLeads.reduce((sum, lead) => sum + lead.value, 0);

          return (
            <section
              key={stage}
              className={overStage === stage ? 'column over' : 'column'}
              onDragOver={(event) => {
                event.preventDefault();
                setOverStage(stage);
              }}
              onDrop={() => dropOn(stage)}
            >
              <header className="column-head">
                <h2>{stage}</h2>
                <span className="count">{stageLeads.length}</span>
                <p>{total.toLocaleString()}</p>
              </header>

              {stageLeads.length === 0 && <p className="empty">No leads here</p>}

              {stageLeads.map((lead) => {
                const owner = reps.find((rep) => rep.id === lead.ownerId);
                return (
                  <article
                    key={lead.id}
                    className={dragged?.id === lead.id ? 'card dragging' : 'card'}
                    draggable
                    onDragStart={(event) => {
                      event.dataTransfer.setData('text/plain', String(lead.id));
                      setDragged(lead);
                    }}
                    onDragEnd={() => {
                      setDragged(null);
                      setOverStage(null);
                    }}
                  >
                    <h3>{lead.company}</h3>
                    <p className="contact">{lead.contactName}</p>
                    <p className="amount">{lead.value.toLocaleString()}</p>

                    {canAssign && (
                      <div className="owner">
                        <span className={owner ? 'avatar' : 'avatar none'} aria-hidden="true">
                          {owner ? initials(owner.name) : '?'}
                        </span>
                        <select
                          aria-label={`Owner of ${lead.company}`}
                          value={lead.ownerId ?? ''}
                          onChange={(event) => changeOwner(lead, Number(event.target.value))}
                        >
                          <option value="" disabled>No owner</option>
                          {reps.map((rep) => (
                            <option key={rep.id} value={rep.id}>{rep.name}</option>
                          ))}
                        </select>
                      </div>
                    )}

                    <select
                      className="move"
                      aria-label={`Move ${lead.company} to another stage`}
                      value=""
                      onChange={(event) => moveLead(lead, event.target.value as Stage)}
                    >
                      <option value="" disabled>Move to...</option>
                      {STAGES.filter((s) => s !== stage).map((s) => <option key={s}>{s}</option>)}
                    </select>
                  </article>
                );
              })}
            </section>
          );
        })}
      </div>
    </>
  );
}

export default Pipeline;