import { useAuth } from 'react-oidc-context';
import { Button } from '@/shared/ui';

interface LoginButtonProps {
  from?: string;
  className?: string;
}

export function LoginButton({ from, className }: LoginButtonProps) {
  const auth = useAuth();
  return (
    <Button
      className={className}
      onClick={() => auth.signinRedirect({ state: from ?? '/' })}
    >
      Continue with Keycloak
    </Button>
  );
}
