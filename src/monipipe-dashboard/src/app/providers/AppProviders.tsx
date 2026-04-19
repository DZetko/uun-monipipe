import type { ReactNode } from 'react';
import { AuthProvider } from './AuthProvider';
import { AuthTokenBridge } from './AuthTokenBridge';
import { QueryProvider } from './QueryProvider';
import { ThemeProvider } from './ThemeProvider';
import { ToasterProvider } from './ToasterProvider';

export function AppProviders({ children }: { children: ReactNode }) {
  return (
    <ThemeProvider>
      <AuthProvider>
        <AuthTokenBridge />
        <QueryProvider>
          {children}
          <ToasterProvider />
        </QueryProvider>
      </AuthProvider>
    </ThemeProvider>
  );
}
