import { LogOut } from 'lucide-react';
import { useAuth } from 'react-oidc-context';
import { Button } from '@/shared/ui';

export function LogoutButton({ className }: { className?: string }) {
  const auth = useAuth();
  return (
    <Button
      variant="ghost"
      size="sm"
      className={className}
      onClick={() => auth.signoutRedirect()}
    >
      <LogOut className="mr-2 h-4 w-4" />
      Log out
    </Button>
  );
}
