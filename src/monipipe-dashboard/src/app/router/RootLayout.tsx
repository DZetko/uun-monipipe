import { Outlet } from 'react-router';

export function RootLayout() {
  return (
    <div className="flex min-h-screen bg-background text-foreground">
      <aside className="hidden w-60 shrink-0 border-r bg-card p-4 md:block" data-testid="app-sidebar-stub">
        <p className="font-semibold">MoniPipe</p>
        <p className="mt-1 text-xs text-muted-foreground">Sidebar wired in Phase 6</p>
      </aside>
      <main className="flex-1 p-6">
        <Outlet />
      </main>
    </div>
  );
}
