// The page where whoever keeps the server takes players out of the ranking, and lets them in again. It asks for the password of
// the secret ADMIN_PASSWORD, in the settings of Cloudflare. Without one, or with a short one, there is no page.
import { partsOf } from './ranking.js';

const MIN_PASSWORD = 12;
const SHOWN = 200;
// Each one is another question to the database, and the free plan has a limit for each request.
const EVENTS_SHOWN = 20;

const HEADERS = {
  'Content-Type': 'text/html; charset=utf-8',
  'Cache-Control': 'no-store',
  'Content-Security-Policy': "default-src 'none'; style-src 'unsafe-inline'; form-action 'self'; frame-ancestors 'none'; base-uri 'none'",
  'Referrer-Policy': 'same-origin',
};

const page = (status, body, headers = {}) => new Response(
  `<!doctype html><html lang="es"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Ranking</title>
<style>body{font:16px system-ui;max-width:48rem;margin:2rem auto;padding:0 1rem}table{border-collapse:collapse;width:100%}td,th{text-align:left;padding:.5rem;border-bottom:1px solid #ccc}.out{color:#777}button{padding:.4rem .8rem}</style>
${body}</html>`, { status, headers: { ...HEADERS, ...headers } });

const escape = (text) => String(text).replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);

/**
 * @param calendar The events.
 * @param run Asks the database for all the rows.
 */
export async function admin(request, calendar, env, run) {
  const password = env.ADMIN_PASSWORD;
  if (typeof password !== 'string' || password.length < MIN_PASSWORD) return page(404, '<p>No hay nada aquí.');
  const address = request.headers.get('CF-Connecting-IP') ?? '';
  if (!(await env.MANY.limit({ key: 'admin' + address })).success) return page(429, '<p>Demasiados intentos. Espera un minuto.');
  if (!(await isRight(request.headers.get('Authorization'), password)))
    return page(401, '<p>Hace falta la contraseña.', { 'WWW-Authenticate': 'Basic realm="Ranking", charset="UTF-8"' });

  const url = new URL(request.url);
  if (request.method === 'POST') {
    // The browser sends the password by itself, so another page could try to use it.
    if (request.headers.get('Origin') !== url.origin) return page(403, '<p>Esa petición no viene de esta página.');
    const form = new URLSearchParams(await request.text());
    const table = form.get('of') === 'event_runs' ? 'event_runs' : 'ranking';
    const [row] = await run(`SELECT key FROM ${table} WHERE id = ?`, Number(form.get('id')));
    // Out of everything, or back to everything.
    if (row) for (const each of ['ranking', 'event_runs']) await run(`UPDATE ${each} SET banned = ? WHERE key = ?`, form.get('out') === '1' ? 1 : 0, row.key);
    return new Response(null, { status: 303, headers: { Location: '/admin' } });
  }
  if (request.method !== 'GET') return page(405, '<p>No se puede.');

  const rows = await run('SELECT id, name, number, score, at, banned FROM ranking LEFT JOIN anonymous USING (key) ORDER BY banned, score DESC, at, id LIMIT ?', SHOWN);
  const events = [];
  for (const { number, skin } of calendar.filter((e) => e.start <= Date.now()).slice(-EVENTS_SHOWN).reverse())
    events.push(`<h2>Evento ${number}: ${escape(skin)}</h2>` + tableOf('event_runs', await run(
      'SELECT id, name, number, score, at, banned FROM event_runs LEFT JOIN anonymous USING (key) WHERE event = ? ORDER BY banned, score DESC, at, id LIMIT ?', number, SHOWN)));
  return page(200, `<h1>Ranking de King of the Street</h1>
<p>«Quitar» saca a un jugador del ranking y de los eventos, y no lo deja volver, aunque siga jugando. Su partida no se toca. Salen los ${SHOWN} primeros, y las fechas son UTC.</p>
${tableOf('ranking', rows)}${events.join('')}`);
}

function tableOf(name, rows) {
  let place = 0;
  const lines = rows.map((row) => {
    const { waves, points } = partsOf(row.score);
    return `<tr class="${row.banned ? 'out' : ''}"><td>${row.banned ? 'Fuera' : ++place}<td>${escape(row.name || `Anónimo(${row.number})`)}<td>${
      waves > 40 ? `Infinito, ${waves - 40}` : `Fase ${Math.ceil(waves / 10)}, oleada ${((waves - 1) % 10) + 1}`}<td>${points}<td>${escape(row.at.slice(0, 16).replace('T', ' '))}<td>
<form method="post" action="/admin"><input type="hidden" name="of" value="${name}"><input type="hidden" name="id" value="${row.id}"><button name="out" value="${row.banned ? 0 : 1}">${row.banned ? 'Volver a admitir' : 'Quitar'}</button></form>`;
  });
  return `<table><tr><th>Puesto<th>Nombre<th>Hasta dónde<th>Puntos<th>Fecha<th></tr>${lines.join('')}</table>${rows.length ? '' : '<p>Todavía no hay nadie.'}`;
}

/** Whatever the name of the user. Both are compared whole, so the time that it takes tells nothing. */
async function isRight(header, password) {
  if (!header?.startsWith('Basic ')) return false;
  let given;
  try {
    given = new TextDecoder().decode(Uint8Array.from(atob(header.slice(6)), (c) => c.charCodeAt(0)));
  } catch {
    return false;
  }
  const digest = async (text) => new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(text)));
  const [one, other] = [await digest(given.slice(given.indexOf(':') + 1)), await digest(password)];
  return one.reduce((same, byte, i) => same & (byte === other[i]), 1) === 1;
}
