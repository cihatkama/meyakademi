import { existsSync, readFileSync } from 'node:fs';
import { createServer } from 'node:net';
import { fileURLToPath } from 'node:url';

/**
 * Host süreçlerinin ortamı. Parola yalnız ortam değişkeninden veya deploy/.env dosyasından okunur,
 * yalnız ortam değişkeniyle Host'a verilir; dosyaya, komut satırına veya çıktıya yazılmaz.
 */
const envFile = fileURLToPath(new URL('../../../deploy/.env', import.meta.url));

function fromEnvFile(): Record<string, string> {
  if (!existsSync(envFile)) return {};
  return Object.fromEntries(
    readFileSync(envFile, 'utf8')
      .split(/\r?\n/)
      .filter((line) => /^\s*[A-Z_]+=/.test(line))
      .map((line) => {
        const at = line.indexOf('=');
        return [line.slice(0, at).trim(), line.slice(at + 1).trim()];
      }),
  );
}

// Yalnız test: konteyner kendinden imzalı sertifika kullanır (M-11 kapsamı dışı, tests/).
function connectionString(server: string, password: string): string {
  return [
    `Server=${server}`,
    'Database=MeyAkademi',
    'User ID=sa',
    `Password="${password.replaceAll('"', '""')}"`,
    'Encrypt=True',
    'TrustServerCertificate=True',
  ].join(';');
}

export function databaseConnection(): string {
  const file = fromEnvFile();
  const password = process.env.E2E_SQL_PASSWORD || file.MSSQL_SA_PASSWORD;
  if (!password) {
    throw new Error('SQL parolası yok: E2E_SQL_PASSWORD veya deploy/.env gerekli (docs/60-isletim/ci.md).');
  }
  const server = process.env.E2E_SQL_SERVER || `127.0.0.1,${file.MSSQL_PORT || '1433'}`;
  return connectionString(server, password);
}

/** Dinlenmeyen bir adres: "veri tabanı erişilemiyor" durumu taklitsiz üretilir. */
export function unreachableDatabaseConnection(): string {
  return connectionString('127.0.0.1,9', 'kullanilmayan-sentetik-deger');
}

/**
 * Boş bir port bulur. Playwright yapılandırmayı işçi süreçlerinde yeniden okur;
 * değer ortam değişkeninde tutulur ki herkes aynı portu görsün.
 */
export async function freePort(variable: string): Promise<number> {
  const existing = process.env[variable];
  if (existing) return Number(existing);
  const port = await new Promise<number>((resolve, reject) => {
    const server = createServer();
    server.once('error', reject);
    server.listen(0, '127.0.0.1', () => {
      const address = server.address();
      server.close(() => {
        if (address && typeof address === 'object') resolve(address.port);
        else reject(new Error('Boş port bulunamadı.'));
      });
    });
  });
  process.env[variable] = String(port);
  return port;
}
