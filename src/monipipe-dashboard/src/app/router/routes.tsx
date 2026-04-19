import { createBrowserRouter, Navigate } from 'react-router';
import { AlertRulesListPage } from '@/pages/alert-rules-list';
import { AlertsListPage } from '@/pages/alerts-list';
import { AuthCallbackPage } from '@/pages/auth-callback';
import { DashboardPage } from '@/pages/dashboard';
import { DatasetDetailPage } from '@/pages/dataset-detail';
import { DatasetsListPage } from '@/pages/datasets-list';
import { LoginPage } from '@/pages/login';
import { NotFoundPage } from '@/pages/not-found';
import { PipelineDetailPage } from '@/pages/pipeline-detail';
import { PipelinesListPage } from '@/pages/pipelines-list';
import { RunDetailPage } from '@/pages/run-detail';
import { RunsListPage } from '@/pages/runs-list';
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
          { path: ROUTES.datasets.list, element: <DatasetsListPage /> },
          { path: '/datasets/:id', element: <DatasetDetailPage /> },
          { path: ROUTES.pipelines.list, element: <PipelinesListPage /> },
          { path: '/pipelines/:id', element: <PipelineDetailPage /> },
          { path: ROUTES.runs.list, element: <RunsListPage /> },
          { path: '/runs/:id', element: <RunDetailPage /> },
          { path: ROUTES.alerts.list, element: <AlertsListPage /> },
          { path: ROUTES.alertRules.list, element: <AlertRulesListPage /> },
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
]);
