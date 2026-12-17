import type { ReactNode } from 'react';
import { sharedTexts } from '@/shared/texts.tr';

export function LoadingState({ label = sharedTexts.loading }: { label?: string }) {
  return (
    <p className="state state-loading" role="status">
      {label}
    </p>
  );
}

interface ErrorStateProps {
  message?: string;
  code?: string | undefined;
  onRetry?: () => void;
}

export function ErrorState({ message = sharedTexts.unexpectedError, code, onRetry }: ErrorStateProps) {
  return (
    <div className="state state-error" role="alert">
      <p>{message}</p>
      {code !== undefined && (
        <p>
          {sharedTexts.errorCode}: {code}
        </p>
      )}
      {onRetry && (
        <button type="button" onClick={onRetry}>
          {sharedTexts.retry}
        </button>
      )}
    </div>
  );
}

export function EmptyState({ message, action }: { message: string; action?: ReactNode }) {
  return (
    <div className="state state-empty">
      <p>{message}</p>
      {action}
    </div>
  );
}

/** Yalnız görünümdür; yetkiyi sunucu denetler. */
export function ForbiddenState() {
  return <p className="state state-error">{sharedTexts.forbidden}</p>;
}
