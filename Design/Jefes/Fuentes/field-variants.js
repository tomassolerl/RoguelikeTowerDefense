// Variantes de los jefes del Campo para el modo infinito, con la misma sartén y la misma cinta que las de las otras fases.
// También el tarro, la nube de polvo y la marca de habilidad bloqueada. Solo para exportar los sprites: node export-field.js.
// Va después de cats.js, bosses.js, street.js, park.js, field.js y variants.js.
// Al aullar, el lobo levanta la cabeza: lo que lleva puesto gira con ella, como en field.js.
const aullando=d=>`<g transform="rotate(-52 188 150) translate(-4,6)">${d}</g>`;
const LOBO=[-50,-72,388,388],ESPANTA=[-58,-104,416,416],TRACTOR=[-106,-112,426,426],OSO=[-24,-44,350,350];
const lobo=f=>({tough:()=>f(pan(207,70,.95,-4)),fast:()=>speed(-44,[206,230,254])+f(tape('M160 82 Q208 52 262 82',160,82,.8))});
const oso=()=>({tough:()=>pan(150,42,1.35,0),fast:()=>speed(-14,[180,206,232])+tape('M74 62 Q150 12 226 62',74,62,.9)});
const CAMPO={
 wolf:['wolf',LOBO,lobo(d=>d)],
 wolf_howl:['wolfHowl',LOBO,lobo(aullando)],
 scarecrow:['scare',ESPANTA,{tough:()=>pan(150,-14,1.1,-4),fast:()=>speed(-44,[190,216,242])+tape('M98 42 Q150 26 206 42',98,42,.9)}],
 tractor:['tractor',TRACTOR,{tough:()=>pan(110,34,1.45,0),fast:()=>speed(-96,[132,158,184])+tape('M176 134 Q244 116 304 142',176,134,.8)}],
 bear:['bear',OSO,oso()],
 bear_eat:['bearEat',OSO,oso()],
 bear_angry:['bearAngry',OSO,oso()]};
const SPRITES={};
const lienzo=(d,b)=>`<svg viewBox="${b.join(' ')}" width="256" height="256" style="display:block">${d}</svg>`;
// Las líneas de velocidad van por detrás del jefe, y la cinta, por delante.
const detras=d=>{const i=d.indexOf('<g');return [d.slice(0,i),d.slice(i)]};
for(const n in CAMPO){const [d,b,v]=CAMPO[n],dibujo=D[d]();SPRITES[n]=lienzo(dibujo,b);SPRITES[n+'_tough']=lienzo(dibujo+v.tough(),b);const [a,c]=detras(v.fast());SPRITES[n+'_fast']=lienzo(a+dibujo+c,b)}
SPRITES.honey_pot=lienzo(D.pot(),[20,30,240,240]);
SPRITES.dust_cloud=lienzo(cloud(0,0,100,1),[-136,-136,272,272]);
SPRITES.ability_blocked=lienzo(bolt(0,0,1).replace(/^<svg[^>]*>|<\/svg>$/g,''),[0,0,60,60]);
// La lámina con todos, para revisarlos: field-variants.html.
function sheetV(){const f=[['wolf','Lobo','#C3CBDD'],['wolf_howl','Aullando','#C3CBDD'],['scarecrow','Espantapájaros','#D6C6F0'],['tractor','Tractor','#F3B7AC'],['bear','Oso goloso','#F2D08C'],['bear_eat','Comiendo','#F2D08C'],['bear_angry','Sin tarro','#F2D08C']];
 return css+`<div style="width:2300px;box-sizing:border-box;background:#354062;display:grid;grid-template-columns:repeat(7,1fr);gap:20px;padding:24px">${['','_tough','_fast'].map(k=>f.map(q=>`<div style="background:${q[2]};border:6px solid ${K};border-radius:26px;text-align:center;padding:14px 0 12px"><div style="display:inline-block">${SPRITES[q[0]+k]}</div><div style="font:30px L">${k==''?q[1]:k=='_tough'?'Más vida':'Más velocidad'}</div></div>`).join('')).join('')}</div>`}
