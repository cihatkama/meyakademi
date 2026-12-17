import AxeBuilder from '@axe-core/playwright';
import { expect, type Page } from '@playwright/test';

/** Sistem durumu kutusu; data-state: checking | ready | not-ready | unreachable. */
export const readiness = (page: Page) => page.getByTestId('readiness');

export const recheckButton = (page: Page) => page.getByRole('button', { name: 'Yeniden denetle' });

/** WCAG 2.1 A ve AA kuralları (REQ-GNL-05). Otomatik denetim kuralların yalnız bir bölümünü kapsar. */
export async function expectNoAccessibilityViolations(page: Page) {
  const result = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa']).analyze();
  expect(result.passes.length, 'axe hiçbir kural çalıştırmadı').toBeGreaterThan(0);
  expect(
    result.violations.map((v) => `${v.id}: ${v.help} -> ${v.nodes.map((n) => n.target.join(' ')).join(', ')}`),
  ).toEqual([]);
}
