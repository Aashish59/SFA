import { useEffect, useState } from 'react';
import { HubConnectionBuilder } from '@microsoft/signalr';

// Returns a number that goes up each time the server says leads have changed
export function useLiveChanges(token: string | undefined) {
  const [changes, setChanges] = useState(0);

  useEffect(() => {
    if (!token) return;

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/sfa', { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build();

    connection.on('leadsChanged', () => setChanges((n) => n + 1));
    connection.onreconnected(() => setChanges((n) => n + 1));
    connection.start().catch((e) => console.warn('Live updates are off:', e));

    return () => {
      connection.stop();
    };
  }, [token]);

  return changes;
}