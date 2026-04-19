import { useSearchParams } from 'react-router';
import { LoginButton } from '@/features/auth/login-with-keycloak';
import { Card, CardContent, CardHeader, CardTitle } from '@/shared/ui';

export function LoginPage() {
  const [params] = useSearchParams();
  const from = params.get('from') ?? '/';

  return (
    <div className="flex min-h-screen items-center justify-center bg-muted/40 p-6">
      <Card className="w-full max-w-sm">
        <CardHeader>
          <CardTitle>Sign in to MoniPipe</CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <p className="text-sm text-muted-foreground">You'll be redirected to Keycloak.</p>
          <LoginButton from={from} className="w-full" />
        </CardContent>
      </Card>
    </div>
  );
}
