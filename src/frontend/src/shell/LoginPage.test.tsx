import { renderToStaticMarkup } from 'react-dom/server';
import { describe, expect, it } from 'vitest';
import { LoginPage } from './LoginPage';
import { ReadinessView, type ReadinessState } from './ReadinessStatus';
import { shellTexts } from './texts.tr';

describe('LoginPage', () => {
  it('girişin henüz olmadığını söyler ve formu kapalı tutar', () => {
    const html = renderToStaticMarkup(<LoginPage />);

    expect(html).toContain(shellTexts.login.notice);
    expect(html).toContain('<fieldset disabled="">');
    expect(html).toContain(shellTexts.readiness.checking);
  });
});

describe('ReadinessView', () => {
  it.each<[ReadinessState, string]>([
    ['checking', shellTexts.readiness.checking],
    ['ready', shellTexts.readiness.ready],
    ['not-ready', shellTexts.readiness.notReady],
    ['unreachable', shellTexts.readiness.unreachable],
  ])('%s durumunu gösterir', (state, text) => {
    const html = renderToStaticMarkup(<ReadinessView state={state} onRetry={() => undefined} />);

    expect(html).toContain(text);
    expect(html.includes('disabled=""')).toBe(state === 'checking');
  });
});
