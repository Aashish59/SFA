import { useState } from 'react';
import { login } from '../api';
import type { Session } from '../types';

function Login({ onLogin }: { onLogin: (session: Session) => void }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  async function handleSubmit() {
    setError('');
    try {
      const session = await login(email, password);
      onLogin(session);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Login failed.');
    }
  }

  return (
    <form
      className="login"
      onSubmit={(event) => {
        event.preventDefault();
        handleSubmit();
      }}
    >
      <h1>Log in</h1>
      <label>
        Email
        <input type="email" required value={email}
          onChange={(event) => setEmail(event.target.value)} />
      </label>
      <label>
        Password
        <input type="password" required value={password}
          onChange={(event) => setPassword(event.target.value)} />
      </label>
      {error && <p className="error">{error}</p>}
      <button>Log in</button>
    </form>
  );
}

export default Login;