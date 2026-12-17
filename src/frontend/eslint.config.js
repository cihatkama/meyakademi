import tseslint from 'typescript-eslint';

/** Modül adı: src/modules/<ad>/... */
const moduleOf = (path) => /\/src\/modules\/([^/]+)/.exec(path)?.[1];

function resolveImport(fromFile, source) {
  if (source.startsWith('@/')) return `/src/${source.slice(2)}`;
  if (!source.startsWith('.')) return undefined;
  return new URL(source, `file:///${fromFile}`).pathname;
}

/** Modüller birbirini içe aktarmaz; kabuk ve ortak kod da modülleri doğrudan içe aktarmaz (ADR-009). */
const moduleBoundaries = {
  create(context) {
    const file = context.filename.replaceAll('\\', '/');
    const check = (node) => {
      const source = node.source?.value;
      if (typeof source !== 'string') return;
      const target = resolveImport(file, source);
      const targetModule = target && moduleOf(target);
      if (targetModule && targetModule !== moduleOf(file)) {
        context.report({
          node,
          message: `"${targetModule}" modülü içe aktarılamaz; yalnız "@/shared" ve "@/shell" kullanılır.`,
        });
      }
    };
    return {
      ImportDeclaration: check,
      ImportExpression: check,
      ExportNamedDeclaration: check,
      ExportAllDeclaration: check,
    };
  },
};

export default tseslint.config(
  { ignores: ['dist/', 'node_modules/'] },
  {
    files: ['**/*.{ts,tsx}'],
    extends: [tseslint.configs.strictTypeChecked],
    languageOptions: {
      parserOptions: { projectService: true },
    },
    plugins: { mey: { rules: { 'module-boundaries': moduleBoundaries } } },
    rules: {
      'mey/module-boundaries': 'error',
      // CSP (M-04): satır içi HTML yok.
      'no-restricted-syntax': [
        'error',
        {
          selector: "JSXAttribute[name.name='dangerouslySetInnerHTML']",
          message: 'dangerouslySetInnerHTML yasaktır.',
        },
      ],
      // TV-01: kişisel veri ve taslak tarayıcıda tutulmaz.
      'no-restricted-globals': ['error', 'localStorage', 'sessionStorage', 'indexedDB'],
      '@typescript-eslint/restrict-template-expressions': ['error', { allowNumber: true }],
    },
  },
);
