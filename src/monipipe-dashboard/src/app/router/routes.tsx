import { createBrowserRouter, Navigate } from 'react-router';
import { AuthCallbackPage } from '@/pages/auth-callback';
import { DashboardPage } from '@/pages/dashboard';
import { LoginPage } from '@/pages/login';
import { NotFoundPage } from '@/pages/not-found';
import { ROUTES } from '@/shared/config/routes';
import { RouterErrorBoundary } from './ErrorBoundary';
import { ProtectedRoute } from './ProtectedRoute';
import { RootLayout } from './RootLayout';

export const router = createBrowserRouter([
  { path: ROUTES.login, element: <LoginPage /> },
  { path: ROUTES.authCallback, element: <AuthCallbackPage /> },
  {
    element: <ProtectedRoute />,
    errorElement: <RouterErrorBoundary />,
    children: [
      {
        element: <RootLayout />,
        children: [
          { index: true, element: <Navigate to={ROUTES.dashboard} replace /> },
          { path: ROUTES.dashboard, element: <DashboardPage /> },
          { path: ROUTES.datasets.list, element: <DashboardPage /> },
          { path: ROUTES.pipelines.list, element: <DashboardPage /> },
          { path: ROUTES.runs.list, element: <DashboardPage /> },
          { path: ROUTES.alerts.list, element: <DashboardPage /> },
          { path: ROUTES.alertRules.list, element: <DashboardPage /> },
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
]);
