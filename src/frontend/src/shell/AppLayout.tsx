import { useState, type ReactNode, type Ref } from 'react';
import { Link } from './navigation';
import type { MenuEntry } from './registry';
import { shellTexts } from './texts.tr';

interface AppLayoutProps {
  menu: readonly MenuEntry[];
  path: string;
  mainRef?: Ref<HTMLElement>;
  children: ReactNode;
}

export function AppLayout({ menu, path, mainRef, children }: AppLayoutProps) {
  // Telefonda menü düğmeyle açılır; başka sayfaya geçince kapalı sayılır.
  const [openAt, setOpenAt] = useState<string | null>(null);
  const open = openAt === path;

  return (
    <>
      <a className="skip-link" href="#content">
        {shellTexts.skipToContent}
      </a>
      <header>
        <span className="app-name">{shellTexts.appName}</span>
        {menu.length > 0 && (
          <button
            type="button"
            className="menu-toggle"
            aria-expanded={open}
            aria-controls="main-menu"
            onClick={() => {
              setOpenAt(open ? null : path);
            }}
          >
            {shellTexts.menu}
          </button>
        )}
      </header>
      <div className="layout">
        {menu.length > 0 && (
          <nav id="main-menu" className={open ? 'open' : undefined} aria-label={shellTexts.mainNavigation}>
            <ul>
              {menu.map((item) => (
                <li key={item.path}>
                  <Link to={item.path} current={item.path === path}>
                    {item.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>
        )}
        <main id="content" tabIndex={-1} ref={mainRef}>
          {children}
        </main>
      </div>
    </>
  );
}
