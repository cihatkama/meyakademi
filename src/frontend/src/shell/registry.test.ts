import { describe, expect, it } from 'vitest';
import type { ModuleManifest } from './module-manifest';
import { collectManifests, matchRoute, visibleMenu } from './registry';

const sample = (name: string, order: number): ModuleManifest => ({
  name,
  routes: [{ path: `/${name}`, permission: `${name}.read`, load: () => Promise.resolve({ default: () => null }) }],
  menu: [{ labelKey: `${name}.title`, path: `/${name}`, permission: `${name}.read`, order }],
  messages: { [`${name}.title`]: `Başlık ${name}` },
});

const manifests = [sample('beta', 2), sample('alpha', 1)];
const session = { permissions: ['alpha.read', 'beta.read'], modules: ['alpha', 'beta'] };

describe('visibleMenu', () => {
  it('oturum yoksa boştur', () => {
    expect(visibleMenu(manifests, null)).toEqual([]);
  });

  it('sıraya göre dizer ve metni çözer', () => {
    expect(visibleMenu(manifests, session).map((m) => m.label)).toEqual(['Başlık alpha', 'Başlık beta']);
  });

  it('izni olmayanı ve kapalı modülü gizler', () => {
    expect(visibleMenu(manifests, { ...session, permissions: ['beta.read'] }).map((m) => m.path)).toEqual(['/beta']);
    expect(visibleMenu(manifests, { ...session, modules: ['alpha'] }).map((m) => m.path)).toEqual(['/alpha']);
  });
});

describe('matchRoute', () => {
  it('oturum yoksa bilinen yolda giriş ekranını verir', () => {
    expect(matchRoute(manifests, null, '/alpha').kind).toBe('login');
    expect(matchRoute(manifests, null, '/yok').kind).toBe('not-found');
  });

  it('izinsiz sayfayı ve kapalı modülü açmaz', () => {
    expect(matchRoute(manifests, session, '/alpha').kind).toBe('page');
    expect(matchRoute(manifests, { ...session, permissions: [] }, '/alpha').kind).toBe('forbidden');
    expect(matchRoute(manifests, { ...session, modules: [] }, '/alpha').kind).toBe('not-found');
  });
});

describe('collectManifests', () => {
  it('klasör adı, rota ve metin hatalarını reddeder', () => {
    const alpha = sample('alpha', 1);
    expect(collectManifests({ '../modules/alpha/index.ts': { manifest: alpha } })).toEqual([alpha]);
    expect(() => collectManifests({ '../modules/x/index.ts': { manifest: alpha } })).toThrow(/klasör/);
    expect(() =>
      collectManifests({
        '../modules/alpha/index.ts': { manifest: alpha },
        '../modules/beta/index.ts': { manifest: { ...sample('beta', 2), routes: alpha.routes } },
      }),
    ).toThrow(/rota/);
    expect(() => collectManifests({ '../modules/alpha/index.ts': { manifest: { ...alpha, messages: {} } } })).toThrow(
      /metni/,
    );
  });
});
