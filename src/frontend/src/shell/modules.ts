import type { ModuleManifest } from './module-manifest';
import { collectManifests } from './registry';

/** Yeni modül yalnız kendi klasörünü ekler; kabuk değişmez. */
export const manifests = collectManifests(
  import.meta.glob<{ manifest: ModuleManifest }>('../modules/*/index.ts', { eager: true }),
);
