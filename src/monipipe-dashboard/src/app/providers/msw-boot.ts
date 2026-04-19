import { env } from '@/shared/config/env';

export async function startMsw(): Promise<void> {
  if (!env.enableMsw) return;
  const { worker } = await import('@/shared/api/mocks/browser');
  await worker.start({
    onUnhandledRequest: 'bypass',
    serviceWorker: { url: '/mockServiceWorker.js' },
  });
}
