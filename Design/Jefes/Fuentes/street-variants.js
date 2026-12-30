// Variantes de los jefes de la Calle para el modo infinito, con la misma sartén y la misma cinta que las de la Casa, y lo que
// sueltan. Solo para exportar los sprites: node export-street.js. Va después de cats.js, bosses.js, street.js y variants.js.
const paraguas={tough:()=>pan(140,50,1,0),fast:()=>speed(-4,[176,206,236])+tape('M90 88 Q146 58 204 82',90,88,.8)};
const CALLE={
 garbage_truck:['truck',[-88,-104,420,420],{tough:()=>pan(238,82,1.1,0),fast:()=>speed(-84,[120,156,192])+tape('M200 116 Q240 104 278 112',200,116,.9)}],
 courier:['courier',[-16,-40,350,350],{tough:()=>pan(150,28,1.2,0),fast:()=>speed(-12,[200,216,232])+tape('M92 72 Q150 46 208 62',92,72)}],
 loud_car:['loud',[-88,-104,420,420],{tough:()=>pan(36,38,1.15,0),fast:()=>speed(-80,[182,204,226])+tape('M-22 88 Q36 78 92 88',-22,88,.9)}],
 pedestrian:['walker',[-35,-118,424,424],paraguas],
 pedestrian_closed:['walkerClosed',[-35,-118,424,424],paraguas]};
const SUELTAN={garbage_bag:['bag',[20,20,260,260]],parcel:['box',[36,54,228,228]]};
const SPRITES={};
const lienzo=(d,b)=>`<svg viewBox="${b.join(' ')}" width="256" height="256" style="display:block">${d}</svg>`;
for(const n in CALLE){const [d,b,v]=CALLE[n];SPRITES[n]=lienzo(D[d](),b);for(const k in v)SPRITES[n+'_'+k]=lienzo((k=='fast'?v[k]().split('<g')[0]:'')+D[d]()+(k=='fast'?'<g'+v[k]().split('<g').slice(1).join('<g'):v[k]()),b)}
for(const n in SUELTAN)SPRITES[n]=lienzo(D[SUELTAN[n][0]](),SUELTAN[n][1]);
// La lámina con todos, para revisarlos: street-variants.html.
function sheetV(){const f=[['garbage_truck','Camión de la basura','#A9DDB8'],['courier','Repartidor','#D3BDF0'],['loud_car','Coche con música','#F3B9DC'],['pedestrian','Peatón con paraguas','#F6DD9A'],['pedestrian_closed','Paraguas cerrado','#F6DD9A']];
 return css+`<div style="width:1840px;box-sizing:border-box;background:#354062;display:grid;grid-template-columns:repeat(5,1fr);gap:20px;padding:24px">${['','_tough','_fast'].map(k=>f.map(q=>`<div style="background:${q[2]};border:6px solid ${K};border-radius:26px;text-align:center;padding:14px 0 12px"><div style="display:inline-block">${SPRITES[q[0]+k]}</div><div style="font:30px L">${k==''?q[1]:k=='_tough'?'Más vida':'Más velocidad'}</div></div>`).join('')).join('')}</div>`}
