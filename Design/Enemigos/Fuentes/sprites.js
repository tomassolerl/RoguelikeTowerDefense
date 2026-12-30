// Los sprites de los enemigos nuevos, a partir de los dibujos de enemies.js. Solo para exportarlos: node export-enemies.js.
// Cada uno: dibujo, encuadre [x, y, ancho, alto] y variantes. Todas las de un enemigo comparten encuadre, para que midan lo mismo.
const ENEMIGOS={
 trench_coat:['coat',[-42,-26,350,350],['','_tough','_fast']],
 pigeon:['pigeon',[-44,-4,326,326],['','_tough','_fast','_high']],
 hamster:['ball',[-42,-24,384,384],['','_tough','_fast']],
 duck:['duck',[-43,-19,344,344],['','_tough','_fast','_high']],
 vole:['vole',[-44,33,330,330],['','_tough','_fast']],
 hen:['hen',[-66,-66,412,412],['','_tough','_fast','_high']],
 chick:['chick',[48,68,228,228],['']],
 egg:['egg',[36,62,228,228],['','_cracked']],
 mound:['mound',[16,56,268,268],['']],
 water_drop:['drop',[42,45,216,216],['']]};
// El huevo cuando está a punto de abrirse, con la raja de la lámina de la gallina.
D.egg_cracked=()=>D.egg()+ln('M90 178 L112 160 L132 182 L154 160 L176 182 L196 164 L210 176',K,8);
const SPRITES={};
const lienzo=(d,b)=>`<svg viewBox="${b.join(' ')}" width="256" height="256" style="display:block">${d}</svg>`;
for(const n in ENEMIGOS){const [d,b,v]=ENEMIGOS[n];for(const k of v)SPRITES[n+k]=lienzo(D[d+k](),b)}
// La bola gira y el hámster no: las marcas del cristal van aparte, con el centro de la bola en el del lienzo.
const marcas=g=>ln('M84 92 Q58 168 88 244',g,8)+el(150,58,14,8,g,6);
for(const k of ['','_tough','_fast']){const g=P.ball[k.slice(1)||'base'].g,b=ENEMIGOS.hamster[1];
 let d=D['ball'+k]();
 for(const m of [ln('M84 92 Q58 168 88 244',g,8),el(150,58,14,8,g,6)]){if(!d.includes(m))throw Error('Falta una marca de la bola'+k);d=d.replace(m,'')}
 SPRITES['hamster_inside'+k]=lienzo(d,b);SPRITES['hamster_shell'+k]=lienzo(marcas(g),b)}
// La lámina con todos, para revisarlos: sprites.html.
function sheetSprites(){return css+`<div style="width:1700px;box-sizing:border-box;background:#354062;display:grid;grid-template-columns:repeat(7,1fr);gap:14px;padding:20px">${Object.keys(SPRITES).map(n=>`<div style="background:#CFE6BE;border:5px solid ${K};border-radius:20px;text-align:center;padding:8px 0;overflow:hidden"><div style="display:inline-block;zoom:.8">${SPRITES[n]}</div><div style="font:20px L">${n}</div></div>`).join('')}</div>`}
