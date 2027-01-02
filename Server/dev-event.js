// Starts the server on this computer with an event that is open from now, to test it: npm run dev:event [minutes]
// It has its own database, in .wrangler, and never touches the published one.
import { spawn } from 'node:child_process';

const minutes = Number(process.argv[2] ?? 30);
if (!(minutes > 0)) throw new Error('How many minutes? For example: npm run dev:event 30');
console.log(`El evento termina dentro de ${minutes} minutos.`);
spawn('npx', ['wrangler', 'dev', '--var', `TEST_START:${new Date().toISOString()}`, '--var', `TEST_MINUTES:${minutes}`],
  { stdio: 'inherit', shell: process.platform === 'win32' }).on('exit', (code) => process.exit(code ?? 0));
