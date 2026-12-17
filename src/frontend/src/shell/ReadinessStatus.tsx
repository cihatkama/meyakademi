import { useCallback, useEffect, useState } from 'react';
import { getReadiness, type Readiness } from '@/shared/api/health';
import { LoadingState } from '@/shared/ui/states';
import { shellTexts } from './texts.tr';

const texts = shellTexts.readiness;
const messages: Record<Readiness, string> = {
  ready: texts.ready,
  'not-ready': texts.notReady,
  unreachable: texts.unreachable,
};

export type ReadinessState = Readiness | 'checking';

export function ReadinessView({ state, onRetry }: { state: ReadinessState; onRetry: () => void }) {
  return (
    <section className="card" aria-labelledby="readiness-title">
      <h2 id="readiness-title">{texts.title}</h2>
      {/* Canlı bölge sabit kalır; ekran okuyucu her değişikliği duyar. */}
      <div aria-live="polite" data-testid="readiness" data-state={state}>
        {state === 'checking' ? (
          <LoadingState label={texts.checking} />
        ) : (
          <p className={state === 'ready' ? 'state' : 'state state-error'}>{messages[state]}</p>
        )}
      </div>
      <button type="button" onClick={onRetry} disabled={state === 'checking'}>
        {texts.recheck}
      </button>
    </section>
  );
}

export function ReadinessStatus() {
  const [attempt, setAttempt] = useState(0);
  const [state, setState] = useState<ReadinessState>('checking');

  useEffect(() => {
    const controller = new AbortController();
    void getReadiness(controller.signal).then((result) => {
      if (!controller.signal.aborted) setState(result);
    });
    return () => {
      controller.abort();
    };
  }, [attempt]);

  const retry = useCallback(() => {
    setState('checking');
    setAttempt((n) => n + 1);
  }, []);

  return <ReadinessView state={state} onRetry={retry} />;
}
