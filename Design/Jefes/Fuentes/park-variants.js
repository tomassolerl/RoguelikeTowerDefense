// Variantes de los jefes del Parque para el modo infinito, con la misma sartén y la misma cinta que las de la Casa y la Calle.
// También el bostezo del niño y la parte de delante de la red. Solo para exportar los sprites: node export-park.js.
// Va después de cats.js, bosses.js, street.js, park.js y variants.js.
// El niño, cansado: los mismos trazos, con los ojos cerrados, la boca abierta y sin brazo que saluda.
D.kidYawn=()=>{const s='#F6C79C',brazo=ln('M168 176 Q210 180 246 160',K,32)+ln('M168 176 Q210 180 246 160',s,16)+ln('M250 158 l20 -10 M252 164 l22 2',K,14)+ln('M250 158 l20 -10 M252 164 l22 2',s,4),
 cara=eye(144,96,16,21)+eye(180,96,15,20)+ln('M126 64 Q138 56 150 62 M176 62 Q186 57 196 64',K,7)+p('M146 124 Q166 132 186 122 Q182 146 164 146 Q150 144 146 124 Z','#A8323A',6),
 kid=D.kid();if(!kid.includes(brazo)||!kid.includes(cara))throw new Error('El niño de park.js ha cambiado');
 return kid.replace(brazo,'').replace(cara,ln('M130 98 Q144 108 158 98 M170 98 Q183 108 194 97',K,8)+ln('M126 72 Q138 62 152 68 M174 68 Q186 62 196 70',K,7)+el(166,133,15,19,'#A8323A',7)+el(166,143,9,7,'#F09A84',0))
 +ln('M170 178 Q214 186 196 150',K,32)+ln('M170 178 Q214 186 196 150',s,16)+el(192,146,13,13,s,7)};
// La red por delante, para dibujar entre las dos partes al gato que lleva dentro.
D.net=()=>ln('M282 4 Q284 78 304 114 M312 8 L314 116 M342 4 Q344 78 328 114 M262 32 Q312 48 364 32 M268 66 Q314 82 358 66','rgba(43,29,27,.55)',4)
 +`<path d="M258 -4 A54 17 0 0 0 366 -4" fill="none" stroke="${K}" stroke-width="17"/><path d="M258 -4 A54 17 0 0 0 366 -4" fill="none" stroke="#F7C53F" stroke-width="6"/>`;
const VUELO=[-42,-74,378,378],NINO=[-52,-76,382,382],PERRERA=[-22,-70,398,398];
const cuervo=ys=>({tough:()=>pan(204,50,1.15,4),fast:()=>speed(-34,ys)+tape('M154 72 Q206 40 256 66',154,72,.9)});
const nino=ys=>({tough:()=>pan(142,42,1.45,0),fast:()=>speed(-34,ys)+tape('M80 74 Q142 42 206 66',80,74)});
const PARQUE={
 crow:['crow',VUELO,cuervo([150,172,194])],
 crow_fly:['crowFly',VUELO,cuervo([252,270,288])],
 kid:['kid',NINO,nino([196,222,248])],
 kid_yawn:['kidYawn',NINO,nino([])],
 bulldog:['dog',[-24,-18,330,330],{tough:()=>pan(218,56,1.3,0),fast:()=>speed(-18,[196,222,248])+tape('M146 86 Q218 40 288 86',146,86)}],
 dog_catcher:['catcher',PERRERA,{tough:()=>pan(134,44,1.3,0),fast:()=>speed(-6,[196,222,248])+tape('M78 66 Q134 40 194 60',78,66,.7)}]};
const SPRITES={};
const lienzo=(d,b)=>`<svg viewBox="${b.join(' ')}" width="256" height="256" style="display:block">${d}</svg>`;
for(const n in PARQUE){const [d,b,v]=PARQUE[n];SPRITES[n]=lienzo(D[d](),b);for(const k in v){const [antes,...resto]=k=='fast'?v[k]().split('<g'):['',v[k]()];SPRITES[n+'_'+k]=lienzo(antes+D[d]()+(k=='fast'?'<g'+resto.join('<g'):resto[0]),b)}}
SPRITES.dog_catcher_net=lienzo(D.net(),PERRERA);
// La lámina con todos, para revisarlos: park-variants.html.
function sheetV(){const f=[['crow','Cuervo','#BFD9C8'],['crow_fly','En el aire','#BFD9C8'],['kid','Niño','#F9D7A8'],['kid_yawn','Se va a casa','#F9D7A8'],['bulldog','Bulldog','#E9C6A4'],['dog_catcher','Señor de la perrera','#B5D3EE']];
 return css+`<div style="width:2140px;box-sizing:border-box;background:#354062;display:grid;grid-template-columns:repeat(6,1fr);gap:20px;padding:24px">${['','_tough','_fast'].map(k=>f.map(q=>`<div style="background:${q[2]};border:6px solid ${K};border-radius:26px;text-align:center;padding:14px 0 12px"><div style="display:inline-block">${SPRITES[q[0]+k]}</div><div style="font:30px L">${k==''?q[1]:k=='_tough'?'Más vida':'Más velocidad'}</div></div>`).join('')).join('')}</div>`}
