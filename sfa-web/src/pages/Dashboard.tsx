import { useEffect, useState } from 'react';
import { getSummary } from '../api';
import type { Summary } from '../types';

function Dashboard({ changes }: { changes: number }) {
  const [summary, setSummary] = useState<Summary | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    getSummary()
      .then((result) => setSummary(result))
      .catch((e: Error) => setError(e.message));
  }, [changes]);

  if (error) return <p className="error">{error}</p>;
  if (!summary) return <p>Loading...</p>;

  const highest = Math.max(1, ...summary.stages.map((s) => s.count));

  return (
    <>
      <h1>Dashboard</h1>

      <div className="tiles">
        <Tile label="Open leads" value={summary.openLeads.toLocaleString()} />
        <Tile label="Pipeline value" value={summary.pipelineValue.toLocaleString()} />
        <Tile label="Won value" value={summary.wonValue.toLocaleString()} />
        <Tile label="Win rate" value={`${summary.winRate}%`} />
      </div>

      <section className="panel">
        <h2>Leads by stage</h2>
        {summary.stages.map((s) => (
          <div key={s.stage} className="bar-row">
            <span>{s.stage}</span>
            <div className="bar-track">
              <div className="bar" style={{ width: `${(s.count / highest) * 100}%` }} />
            </div>
            <strong>{s.count}</strong>
          </div>
        ))}
      </section>

      <section className="panel">
        <h2>Rep results</h2>
        <table>
          <thead>
            <tr><th>Rep</th><th>Leads</th><th>Won</th><th>Won value</th></tr>
          </thead>
          <tbody>
            {summary.reps.map((rep) => (
              <tr key={rep.name}>
                <td>{rep.name}</td>
                <td>{rep.leads}</td>
                <td>{rep.won}</td>
                <td>{rep.wonValue.toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </>
  );
}

function Tile({ label, value }: { label: string; value: string }) {
  return (
    <div className="tile">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}

export default Dashboard;