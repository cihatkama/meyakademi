import type { ComponentType } from 'react';

export interface ModuleRoute {
  /** Sabit yol. Parametreli yol henüz desteklenmez. */
  path: string;
  permission: string;
  load: () => Promise<{ default: ComponentType }>;
}

export interface ModuleMenuItem {
  labelKey: string;
  path: string;
  permission: string;
  order: number;
}

export interface ModuleManifest {
  /** Klasör adı ve backend IModule.Name ile aynı. */
  name: string;
  routes: readonly ModuleRoute[];
  menu: readonly ModuleMenuItem[];
  /** Modülün Türkçe metinleri; menu[].labelKey buradan çözülür. */
  messages: Readonly<Record<string, string>>;
}
