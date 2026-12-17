import { useSyncExternalStore, type MouseEvent, type ReactNode } from 'react';

const listeners = new Set<() => void>();

function subscribe(listener: () => void) {
  listeners.add(listener);
  window.addEventListener('popstate', listener);
  return () => {
    listeners.delete(listener);
    window.removeEventListener('popstate', listener);
  };
}

export const usePath = () => useSyncExternalStore(subscribe, () => window.location.pathname);

export function navigate(path: string) {
  window.history.pushState(null, '', path);
  listeners.forEach((listener) => {
    listener();
  });
}

interface LinkProps {
  to: string;
  children: ReactNode;
  current?: boolean;
}

export function Link({ to, children, current = false }: LinkProps) {
  const onClick = (event: MouseEvent) => {
    // Yeni sekme gibi tarayıcı davranışları korunur.
    if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    navigate(to);
  };
  return (
    <a href={to} onClick={onClick} aria-current={current ? 'page' : undefined}>
      {children}
    </a>
  );
}
