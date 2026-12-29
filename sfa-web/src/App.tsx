import { useState } from 'react';
import { clearSession, getSession, saveSession } from './api';
import Dashboard from './pages/Dashboard';
import Login from './pages/Login';
import Pipeline from './pages/Pipeline';
import type { Session } from './types';
import Admin from './pages/Admin';
import { useLiveChanges } from './useLiveChanges';

type Page = 'dashboard' | 'pipeline' | 'admin';

function App() {
  const [session, setSession] = useState<Session | null>(getSession);
  const [page, setPage] = useState<Page>('dashboard');

  function handleLogin(newSession: Session) {
    saveSession(newSession);
    setSession(newSession);
    setPage('dashboard');
  }

  function handleLogout() {
    clearSession();
    setSession(null);
  }
  const changes = useLiveChanges(session?.token);

  if (!session) return <Login onLogin={handleLogin} />;

  return (
    <>
      <header className="topbar">
        <strong>SFA</strong>

        <nav>
          <button className={page === 'dashboard' ? 'active' : ''}
            onClick={() => setPage('dashboard')}>Dashboard</button>
          <button className={page === 'pipeline' ? 'active' : ''}
            onClick={() => setPage('pipeline')}>Pipeline</button>
          {session.user.role === 'Admin' && (
            <button className={page === 'admin' ? 'active' : ''}
              onClick={() => setPage('admin')}>Admin</button>
          )}
        </nav>
        <span>{session.user.name} ({session.user.role})</span>
        <button onClick={handleLogout}>Log out</button>
      </header>
      <main>
        {page === 'dashboard' && <Dashboard changes={changes} />}
        {page === 'pipeline' && <Pipeline user={session.user} changes={changes} />}
        {page === 'admin' && <Admin />}
      </main>
    </>
  );
}

export default App;