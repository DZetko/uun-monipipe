import { Outlet } from 'react-router';
import { AppSidebar } from '@/widgets/app-sidebar';

export function RootLayout() {
  return (
    <div className="flex min-h-screen bg-background text-foreground">
      <AppSidebar />
      <main className="flex-1 p-6">
        <Outlet />
      </main>
    </div>
  );
}
