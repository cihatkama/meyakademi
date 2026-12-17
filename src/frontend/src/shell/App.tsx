import { lazy, Suspense, useEffect, useRef, type ComponentType, type LazyExoticComponent } from 'react';
import { EmptyState, ForbiddenState, LoadingState } from '@/shared/ui/states';
import { AppLayout } from './AppLayout';
import { ErrorBoundary } from './ErrorBoundary';
import { LoginPage } from './LoginPage';
import type { ModuleRoute } from './module-manifest';
import { manifests } from './modules';
import { Link, usePath } from './navigation';
import { matchRoute, visibleMenu, type RouteMatch, type Session } from './registry';
import { shellTexts } from './texts.tr';

// A4.1'e kadar oturum yoktur. Uydurma kullanıcı veya izin üretilmez.
const session = null as Session | null;

const pages = new Map<ModuleRoute, LazyExoticComponent<ComponentType>>(
  manifests.flatMap((m) => m.routes).map((route) => [route, lazy(route.load)]),
);

function titleOf(match: RouteMatch): string | undefined {
  switch (match.kind) {
    case 'login':
      return shellTexts.login.title;
    case 'home':
      return shellTexts.home.title;
    case 'forbidden':
      return shellTexts.forbiddenTitle;
    case 'not-found':
      return shellTexts.notFound.title;
    case 'page':
      // Modül sayfasının başlığı menü metninden gelir.
      return undefined;
  }
}

function Content({ match }: { match: RouteMatch }) {
  switch (match.kind) {
    case 'login':
      return <LoginPage />;
    case 'home':
      return (
        <>
          <h1>{shellTexts.home.title}</h1>
          <EmptyState message={shellTexts.home.empty} />
        </>
      );
    case 'forbidden':
      return (
        <>
          <h1>{shellTexts.forbiddenTitle}</h1>
          <ForbiddenState />
        </>
      );
    case 'not-found':
      return (
        <>
          <h1>{shellTexts.notFound.title}</h1>
          <Link to="/">{shellTexts.notFound.home}</Link>
        </>
      );
    case 'page': {
      const Page = pages.get(match.route);
      return Page ? (
        <Suspense fallback={<LoadingState />}>
          <Page />
        </Suspense>
      ) : null;
    }
  }
}

export function App() {
  const path = usePath();
  const match = matchRoute(manifests, session, path);
  const menu = visibleMenu(manifests, session);
  const main = useRef<HTMLElement>(null);
  const previousPath = useRef(path);

  const title = titleOf(match) ?? menu.find((item) => item.path === path)?.label;

  useEffect(() => {
    document.title = title === undefined ? shellTexts.appName : `${title} · ${shellTexts.appName}`;
  }, [title]);

  // Sayfa değişince odak içeriğe taşınır (klavye ve ekran okuyucu).
  useEffect(() => {
    if (previousPath.current !== path) main.current?.focus();
    previousPath.current = path;
  }, [path]);

  return (
    <AppLayout menu={menu} path={path} mainRef={main}>
      <ErrorBoundary key={path}>
        <Content match={match} />
      </ErrorBoundary>
    </AppLayout>
  );
}
