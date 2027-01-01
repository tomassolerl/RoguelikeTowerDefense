// Iconos de las habilidades activas: node abilities.js
// Crea un SVG por habilidad en esta carpeta y su PNG en la del juego. Necesita Playwright con Chromium.
const fs=require('fs'),path=require('path'),{chromium}=require('playwright');
const out=path.join(__dirname,'../../../../../Assets/KingOfTheStreet/Resources/Sprites/Interface/Abilities');
const K='#2B1D1B';
const p=(d,f='none',w=5)=>`<path d="${d}" fill="${f}"${w?` stroke="${K}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`:''}/>`;
const e=(x,y,rx,ry,f,w=5)=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${f}"${w?` stroke="${K}" stroke-width="${w}"`:''}/>`;
// Línea de color con contorno
const l=(d,c,w=5)=>p(d,'none',w+8)+`<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
const g=(t,s)=>`<g transform="${t}">${s}</g>`;
const star=(x,y,r,f='#F7C53F',w=4)=>p(Array.from({length:10},(_,i)=>{const a=Math.PI*(i/5-.5),q=i%2?r*.5:r;return `${i?'L':'M'}${(x+q*Math.cos(a)).toFixed(1)} ${(y+q*Math.sin(a)).toFixed(1)}`}).join(' ')+' Z',f,w);

const pin=p('M0 -27 C7 -27 9 -21 7 -14 C5 -8 12 0 12 11 C12 20 8 26 6 27 L-6 27 C-8 26 -12 20 -12 11 C-12 0 -5 -8 -7 -14 C-9 -21 -7 -27 0 -27 Z','#FFF8EC')+`<path d="M-5.5 -12 H5.5 M-5 -6.5 H5" stroke="#C93A2E" stroke-width="3.6"/>`;
const maraca=(c,d)=>l('M0 8 L0 40','#C98A4B',6)+e(0,-10,18,21,c)+`<path d="M-15 -11 Q0 -3 15 -11" fill="none" stroke="${d}" stroke-width="6"/>`+e(-7,-20,4,5,'rgba(255,255,255,.6)',0);

const ICONS={
 // Caza: un zarpazo
 hunt:[[6,40,38,6],[7,66,56,12],[18,84,48,48]].map(([x,y,X,Y])=>p(`M${x} ${y} Q${(x+X)/2-9} ${(y+Y)/2-9} ${X} ${Y} Q${(x+X)/2+6} ${(y+Y)/2+6} ${x} ${y} Z`,'#FFF8EC',4)).join('')
  +g('translate(65 62) rotate(-28)',[[-21,-21],[0,-31],[21,-21]].map(([x,y])=>p(`M${x-5.5} ${y+4} L${x} ${y-13} L${x+5.5} ${y+4} Z`,'#FFF8EC',4)).join('')
   +p('M0 -22 C24 -22 31 -6 30 10 C29 28 16 34 0 34 C-16 34 -29 28 -30 10 C-31 -6 -24 -22 0 -22 Z','#F28C34')+e(-20,-14,9,10.5,'#F28C34')+e(20,-14,9,10.5,'#F28C34')+e(0,-22,9.5,11.5,'#F28C34')+p('M0 0 C10 0 17 9 16 16 C14 24 -14 24 -16 16 C-17 9 -10 0 0 0 Z','#F2A7B0',0)+[[-20,-13],[0,-20],[20,-13]].map(([x,y])=>e(x,y,3.6,4.6,'#F2A7B0',0)).join('')),
 // Bombardeo: una bomba sobre la diana
 bombardment:e(50,54,39,39,'#FFF8EC')+e(50,54,27,27,'#E5533D',0)+p('M50 4 V22 M50 86 V98 M0 54 H18 M82 54 H100'.replace('M0','M3').replace('H100','H97'),'none',6)
  +e(48,60,24,24,'#4F5068')+p('M52 30 L66 38 L61 46 L48 38 Z','#7C7F9C',4)+p('M60 32 Q66 18 78 22','none',9)+`<path d="M60 32 Q66 18 78 22" fill="none" stroke="#C98A4B" stroke-width="4" stroke-linecap="round"/>`+star(83,20,12)+e(39,52,5,8,'rgba(255,255,255,.55)',0),
 // Bilis: un charco que salpica en todas direcciones
 bile:p('M50 20 C57 20 57 34 64 34 C72 34 76 23 84 29 C91 35 78 43 80 51 C82 59 95 58 94 68 C93 78 78 72 71 77 C65 82 66 94 56 94 C46 94 48 82 41 78 C33 74 22 84 14 76 C7 68 21 60 21 52 C21 44 8 40 13 31 C18 23 29 34 36 33 C43 32 43 20 50 20 Z','#9BCB3C')
  +e(44,48,11,11,'#C9EC6B',4)+e(63,62,6,6,'#C9EC6B',4)+e(40,69,4.5,4.5,'#C9EC6B',3.5)+e(40,44,3.2,3.2,'#fff',0)+e(66,12,7,7,'#C9EC6B',4)+e(33,10,5,5,'#9BCB3C',4),
 // Pleno: la bola contra los bolos
 strike:g('translate(26 38) rotate(-24)',pin)+g('translate(76 38) rotate(24)',pin)+g('translate(51 31)',pin)+e(50,71,24,24,'#D63B30')+e(40,61,8,5,'rgba(255,255,255,.45)',0)+e(53,62,3.4,3.4,K,0)+e(62,65,3.4,3.4,K,0)+e(55,71,3.4,3.4,K,0)+star(14,80,10)+star(87,80,10),
 // Punto rojo: el punto del láser y una flecha hacia atrás
 red_dot:p('M84 82 C96 40 62 14 34 26 L29 12 L6 37 L39 54 L35 41 C54 34 70 50 64 78 Z','#FFF8EC')+e(48,72,21,21,'#FF5A4F')+e(48,72,9,9,'#FFE1DC',0),
 // Concierto: una nota que llena el mapa
 concert:l('M15 30 Q4 50 15 70','#FFF8EC',5)+l('M85 30 Q96 50 85 70','#FFF8EC',5)+p('M36 24 L74 12 L74 66 L65 66 L65 34 L45 40 L45 77 L36 77 Z','#F7C53F')+e(35,77,13.5,11,'#F7C53F')+e(64,67,13.5,11,'#F7C53F')+p('M45 31 L65 25','none',0),
 // Torbellino: un remolino de viento
 whirl:p('M12 20 C12 6 88 6 88 20 C88 30 78 35 74 37 C80 45 72 51 68 53 C73 61 65 66 60 68 C63 77 56 93 42 95 C48 86 42 78 40 70 C32 67 30 59 34 53 C22 50 20 42 25 36 C17 33 12 28 12 20 Z','#BFE6F2')
  +e(50,20,38,11,'#E9F8FC')+e(50,20,20,4.5,'#7CC0D8',0)+['M25 37 C34 45 62 45 74 37','M34 54 C42 60 58 60 68 53','M40 70 C46 73 54 73 60 68'].map(d=>p(d,'none',4.5)).join('')+l('M10 58 Q18 64 24 60','#FFF8EC',4)+l('M76 74 Q84 78 92 70','#FFF8EC',4),
 // Fiesta en la playa: dos maracas
 party:g('translate(36 42) rotate(-32)',maraca('#E5533D','#FFF8EC'))+g('translate(64 42) rotate(32)',maraca('#F7C53F','#2E9E6B'))+star(50,13,10,'#F58FB0')+e(50,90,5,5,'#5FB3E0',4)+e(12,70,5,5,'#8ED05A',4)+e(88,70,5,5,'#F58FB0',4),
 // Nave nodriza: el platillo y su rayo
 mothership:p('M34 52 L66 52 L86 95 L14 95 Z','#FFF0A0')+p('M43 56 L57 56 L64 93 L36 93 Z','#FFFBE0',0)+p('M28 36 C28 2 72 2 72 36 Z','#CFEAF7')+e(41,20,4,8,'#fff',0)+p('M4 42 C14 28 86 28 96 42 C88 62 12 62 4 42 Z','#6CC04A')+p('M14 47 C34 55 66 55 86 47 C76 58 24 58 14 47 Z','#3F8C32',0)+[22,50,78].map((x,i)=>e(x,i==1?45:42,4.6,4.6,'#F7C53F',3.5)).join(''),
 // Gran ola
 big_wave:p('M5 90 C5 46 24 12 60 12 C84 12 96 30 92 48 C88 62 70 62 68 50 C67 44 72 40 76 42 C72 32 54 34 52 52 C50 72 72 80 95 78 L95 94 L5 94 Z','#4FB0E6')+p('M17 84 C18 56 30 30 52 24 C36 42 34 66 46 84 Z','#8FD6F7',0)+p('M40 92 C52 80 74 84 92 88 L92 91 L40 91 Z','#2F86C0',0)
  +e(74,16,9,8,'#FFF8EC',4)+e(88,28,8,8,'#FFF8EC',4)+e(58,11,8,6.5,'#FFF8EC',4)+e(92,45,5.5,5.5,'#FFF8EC',4)};

(async()=>{
 fs.mkdirSync(out,{recursive:true});
 const browser=await chromium.launch(),page=await browser.newPage({viewport:{width:256,height:256}});
 for(const [id,drawing] of Object.entries(ICONS)){
  const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="-2 -2 104 104">${drawing}</svg>`;
  fs.writeFileSync(path.join(__dirname,id+'.svg'),svg+'\n');
  await page.setContent(`<style>body{margin:0}svg{display:block}</style>${svg}`);
  await page.screenshot({path:path.join(out,id+'.png'),omitBackground:true});
 }
 await browser.close();
 console.log(Object.keys(ICONS).length+' iconos en '+path.normalize(out));
})();
