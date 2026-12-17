import type { ModuleManifest, ModuleMenuItem, ModuleRoute } from './module-manifest';

/** Sunucunun bildirdiği oturum bilgisi (A4.1'de GET /api/v1/identity/me). */
export interface Session {
  permissions: readonly string[];
  /** Açık modüller. */
  modules: readonly string[];
}

export interface MenuEntry extends ModuleMenuItem {
  label: string;
}

/** Bulunan manifestleri doğrular; hatalı kayıt açılışta görünür olsun. */
export function collectManifests(
  found: Readonly<Record<string, { manifest: ModuleManifest }>>,
): ModuleManifest[] {
  const paths = new Set<string>(['/']);
  return Object.entries(found).map(([file, { manifest }]) => {
    if (!file.endsWith(`/${manifest.name}/index.ts`)) {
      throw new Error(`Modül adı klasörle aynı olmalı: ${file}`);
    }
    for (const { path } of manifest.routes) {
      if (paths.has(path)) throw new Error(`Yinelenen rota: ${path}`);
      paths.add(path);
    }
    for (const { labelKey } of manifest.menu) {
      if (!(labelKey in manifest.messages)) throw new Error(`Menü metni yok: ${labelKey}`);
    }
    return manifest;
  });
}

// Menü süzme yalnız kolaylıktır; her istek sunucuda ayrıca yetkilendirilir.
const enabled = (manifests: readonly ModuleManifest[], session: Session) =>
  manifests.filter((m) => session.modules.includes(m.name));

export function visibleMenu(manifests: readonly ModuleManifest[], session: Session | null): MenuEntry[] {
  if (!session) return [];
  return enabled(manifests, session)
    .flatMap((m) =>
      m.menu
        .filter((item) => session.permissions.includes(item.permission))
        .map((item) => ({ ...item, label: m.messages[item.labelKey] ?? item.labelKey })),
    )
    .sort((a, b) => a.order - b.order);
}

export type RouteMatch =
  | { kind: 'home' }
  | { kind: 'login' }
  | { kind: 'page'; route: ModuleRoute }
  | { kind: 'forbidden' }
  | { kind: 'not-found' };

export function matchRoute(
  manifests: readonly ModuleManifest[],
  session: Session | null,
  path: string,
): RouteMatch {
  if (!session) {
    const known = path === '/' || manifests.some((m) => m.routes.some((r) => r.path === path));
    return known ? { kind: 'login' } : { kind: 'not-found' };
  }
  if (path === '/') return { kind: 'home' };
  // Kapalı modülün rotası yok sayılır.
  const route = enabled(manifests, session)
    .flatMap((m) => m.routes)
    .find((r) => r.path === path);
  if (!route) return { kind: 'not-found' };
  return session.permissions.includes(route.permission) ? { kind: 'page', route } : { kind: 'forbidden' };
}
