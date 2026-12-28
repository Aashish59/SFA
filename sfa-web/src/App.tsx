import { useState } from 'react';
import { clearSession, getSession, saveSession } from './api';
import Login from './pages/Login';
import type { Session } from './types';

function App() {
  const [session, setSession] = useState<Session | null>(getSession);

  function handleLogin(newSession: Session) {
    saveSession(newSession);
    setSession(newSession);
  }

  function handleLogout() {
    clearSession();
    setSession(null);
  }

  if (!session) return <Login onLogin={handleLogin} />;

  return (
    <main>
      <h1>Hello, {session.user.name}</h1>
      <p>Your role is {session.user.role}.</p>
      <button onClick={handleLogout}>Log out</button>
    </main>
  );
}

export default App;