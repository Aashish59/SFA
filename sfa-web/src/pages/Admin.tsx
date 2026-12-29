import { useEffect, useState } from 'react';
import { createTerritory, createUser, getTerritories, getUsers, setTerritory } from '../api';
import { ROLES } from '../types';
import type { Role, Territory, UserDetails } from '../types';

function Admin() {
  const [users, setUsers] = useState<UserDetails[]>([]);
  const [territories, setTerritories] = useState<Territory[]>([]);
  const [version, setVersion] = useState(0);
  const [error, setError] = useState('');

  const [territoryName, setTerritoryName] = useState('');
  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState<Role>('Rep');

  // Load both lists, and load them again whenever version changes
  useEffect(() => {
    Promise.all([getUsers(), getTerritories()])
      .then(([userList, territoryList]) => {
        setUsers(userList);
        setTerritories(territoryList);
      })
      .catch((e: Error) => setError(e.message));
  }, [version]);

  // Run a change, then reload the lists. Returns true if it worked
  async function run(action: () => Promise<unknown>) {
    setError('');
    try {
      await action();
      setVersion((v) => v + 1);
      return true;
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Something went wrong.');
      return false;
    }
  }

  async function addTerritory() {
    const worked = await run(() => createTerritory(territoryName));
    if (worked) setTerritoryName('');
  }

  async function addUser() {
    const worked = await run(() => createUser({ name, email, password, role }));
    if (worked) {
      setName('');
      setEmail('');
      setPassword('');
      setRole('Rep');
    }
  }

  return (
    <>
      <h1>Admin</h1>
      {error && <p className="error">{error}</p>}

      <section className="panel">
        <h2>Territories</h2>
        <p>{territories.length === 0 ? 'None yet' : territories.map((t) => t.name).join(', ')}</p>
        <form className="inline-form"
          onSubmit={(event) => { event.preventDefault(); addTerritory(); }}>
          <label>
            New territory
            <input required maxLength={100} value={territoryName}
              onChange={(event) => setTerritoryName(event.target.value)} />
          </label>
          <button>Add territory</button>
        </form>
      </section>

      <section className="panel">
        <h2>Add a user</h2>
        <form className="inline-form"
          onSubmit={(event) => { event.preventDefault(); addUser(); }}>
          <label>
            Name
            <input required maxLength={100} value={name}
              onChange={(event) => setName(event.target.value)} />
          </label>
          <label>
            Email
            <input type="email" required value={email}
              onChange={(event) => setEmail(event.target.value)} />
          </label>
          <label>
            Password (10 or more characters)
            <input type="password" required minLength={10} autoComplete="new-password"
              value={password} onChange={(event) => setPassword(event.target.value)} />
          </label>
          <label>
            Role
            <select value={role} onChange={(event) => setRole(event.target.value as Role)}>
              {ROLES.map((r) => <option key={r}>{r}</option>)}
            </select>
          </label>
          <button>Add user</button>
        </form>
      </section>

      <section className="panel">
        <h2>Users</h2>
        <table>
          <thead>
            <tr><th>Name</th><th>Email</th><th>Role</th><th>Territory</th></tr>
          </thead>
          <tbody>
            {users.map((user) => (
              <tr key={user.id}>
                <td>{user.name}</td>
                <td>{user.email}</td>
                <td>{user.role}</td>
                <td>
                  {user.role === 'Rep' ? (
                    <select
                      aria-label={`Territory of ${user.name}`}
                      value={user.territoryId ?? ''}
                      onChange={(event) => {
                        const territoryId = Number(event.target.value);
                        run(() => setTerritory(user.id, territoryId));
                      }}
                    >
                      <option value="" disabled>Not set</option>
                      {territories.map((t) => (
                        <option key={t.id} value={t.id}>{t.name}</option>
                      ))}
                    </select>
                  ) : 'Not needed'}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </>
  );
}

export default Admin;