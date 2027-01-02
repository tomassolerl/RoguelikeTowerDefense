// Dibuja los aspectos de los eventos a partir de los dibujos de cada gato: node skins.js [carpeta]
// Necesita Playwright con Chromium. Cada aspecto cambia colores en los 12 dibujos del gato, en sus ojos cerrados y en los que miran
// arriba, así que las mejoras se siguen viendo. Los sprites van en Sprites/Skins, con el nombre del gato delante: así se mueven
// igual que él, porque movement.json los encuentra por el principio del nombre.
// Las medidas están en el cuadro de 300 de cats.js; los sprites son de 256.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const SPRITES=path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
const out=process.argv[2]||path.join(SPRITES,'Skins');
const LOOKS=['','_1','_2','_3a','_4a','_5a','_3b','_4b','_5b','_3c','_4c','_5c','_lids','_gaze'];
const blob=(d,f)=>`<path d="${d}" fill="${f}"/>`;
const DARK='#4B4049',ORANGE='#DB8A45',CREAM='#EDBE86',WHITE='#FCF6EC',GREEN='#BFE3A0';
// El brillo de cada pupila, que sigue blanco. Los ojos que miran arriba lo tienen en otro sitio.
const near=(x,y,list,r)=>list.some(q=>Math.hypot(x-q[0],y-q[1])<r);
const SKINS={
 // Carey: negro con manchas naranjas y crema, una gran mancha blanca del cuello a la barriga, puntas blancas y ojos verdes.
 basic_cat_tortie:{cat:'basic_cat',
  // Colores del dibujo de partida que son pelo, y el que toman. "patches" se pinta solo encima de ellos.
  fur:{'242,140,56':DARK,'184,90,28':(x,y)=>y<43?'#2B1D1A':DARK,'255,226,184':(x,y)=>y>183?WHITE:CREAM},
  other:{'255,255,255':(x,y,look)=>{
   if(y<84||y>136||x<92||x>208)return '#FFFFFF';
   return near(x,y,look==='_gaze'?[[116.5,97],[186.5,97]]:[[110,106.5],[180.5,106.5]],6)?'#FFFFFF':GREEN}},
  patches:
   // Cara: la mancha crema entre los ojos, la naranja de la izquierda y las pequeñas de la derecha.
   blob('M150 34 C158 46 152 60 158 76 C164 96 152 116 156 134 C140 140 112 142 92 136 C78 128 84 116 92 100 C84 88 96 76 112 78 C128 80 138 70 138 56 C140 46 144 40 150 34 Z',ORANGE)
   +blob('M150 62 C155 84 149 108 152 130 C142 132 136 122 138 106 C140 90 144 78 150 62 Z',CREAM)
   +blob('M62 128 C74 124 86 136 100 148 C110 160 104 170 92 166 C76 158 62 146 62 128 Z',ORANGE)
   +blob('M176 52 C190 46 206 56 210 70 C202 78 188 70 180 66 C174 62 172 56 176 52 Z',ORANGE)
   +blob('M212 112 C226 108 238 116 236 128 C228 140 214 134 208 126 C206 118 208 114 212 112 Z',ORANGE)
   +blob('M68 60 C76 52 88 54 90 62 C86 72 74 74 68 60 Z',ORANGE)
   // Oreja derecha.
   +blob('M214 40 L236 18 L230 88 C220 76 214 60 214 40 Z',ORANGE)
   // Hocico: la mitad derecha, oscura con una mancha.
   +blob('M154 138 C168 122 190 126 196 142 C194 166 172 178 152 176 C156 164 150 152 154 138 Z',DARK)
   +blob('M164 146 C174 138 186 142 186 150 C182 160 168 160 164 146 Z',ORANGE)
   // Cuerpo: la pata de la derecha, naranja con manchas; la otra, negra.
   +blob('M176 184 L222 190 L222 280 L170 280 C178 250 180 220 176 184 Z',ORANGE)
   +blob('M192 200 C204 198 208 212 202 222 C192 226 184 212 192 200 Z',DARK)
   +blob('M88 236 C100 232 112 244 110 262 C104 272 92 272 86 262 Z',ORANGE)
   // La gran mancha blanca.
   +blob('M94 187 L206 187 C200 200 188 206 180 222 C186 246 182 262 180 282 L120 282 C116 260 120 244 120 226 C112 206 100 204 94 178 Z',WHITE)
   // Cola: oscura con dos anillos.
   +blob('M210 204 L264 220 L254 236 L206 214 Z',DARK)+blob('M232 190 L266 196 L264 210 L230 202 Z',ORANGE)+blob('M232 156 L262 156 L264 172 L236 170 Z',ORANGE)
   // Punta blanca de la pata que araña.
   +blob('M30 170 L84 170 C72 188 72 214 84 234 L30 234 Z',WHITE)
   // Y la de la otra.
   +'<ellipse cx="206" cy="247" rx="27" ry="21" fill="'+WHITE+'"/>'}};
const svg=s=>'data:image/svg+xml;base64,'+Buffer.from(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 300 300" width="256" height="256">${s}</svg>`).toString('base64');
const hex=c=>[1,3,5].map(i=>parseInt(c.slice(i,i+2),16));
const rgb=k=>k.split(',').map(Number);
// Lo que no cambia de color: el trazo y lo que llevan las mejoras.
const SAME=['43,29,26','255,255,255','232,72,63','255,122,42','255,197,46','63,157,76','125,90,53','255,216,74','255,210,60','244,163,168','255,90,77','77,163,255','87,200,77','122,63,192'];

/** Cada píxel es un color de la lista o, en los bordes, la mezcla de dos. Se cambian los dos y se vuelven a mezclar. */
async function paint({source,from,to,fur,patches,size}){
 const read=async u=>{const i=new Image();i.src=u;await i.decode();const c=document.createElement('canvas');c.width=c.height=size;const x=c.getContext('2d');x.drawImage(i,0,0,size,size);return x.getImageData(0,0,size,size)};
 const im=await read(source),d=im.data,mark=(await read(patches)).data,seen=new Map();
 const split=c=>{let best=1e9,r;
  from.forEach((A,i)=>{const e=(c[0]-A[0])**2+(c[1]-A[1])**2+(c[2]-A[2])**2;if(e<best){best=e;r=[i,i,0]}});
  if(best>40)for(let i=0;i<from.length;i++)for(let j=i+1;j<from.length;j++){
   const A=from[i],v=from[j].map((n,k)=>n-A[k]),w=c.map((n,k)=>n-A[k]);
   const s=Math.max(0,Math.min(1,(w[0]*v[0]+w[1]*v[1]+w[2]*v[2])/(v[0]**2+v[1]**2+v[2]**2)));
   const e=w.reduce((n,q,k)=>n+(q-s*v[k])**2,25);if(e<best){best=e;r=[i,j,s]}}
  return r};
 for(let k=0;k<size*size;k++){
  const q=k*4;if(!d[q+3])continue;
  const c=[d[q],d[q+1],d[q+2]],id=c.join();if(!seen.has(id))seen.set(id,split(c));
  const [a,b,t]=seen.get(id),m=mark[q+3]/255;
  const now=i=>{const n=to[i]?to[i][k]:from[i];return i<fur?n.map((v,j)=>v+(mark[q+j]-v)*m):n};
  const A=now(a),B=now(b);
  for(let j=0;j<3;j++)d[q+j]=Math.max(0,Math.min(255,c[j]+(A[j]-from[a][j])*(1-t)+(B[j]-from[b][j])*t))}
 const c=document.createElement('canvas');c.width=c.height=size;c.getContext('2d').putImageData(im,0,0);return c.toDataURL('image/png')}

(async()=>{
 fs.mkdirSync(out,{recursive:true});
 const browser=await chromium.launch(),page=await browser.newPage();
 for(const [id,skin] of Object.entries(SKINS))for(const look of LOOKS){
  const changes={...skin.fur,...skin.other},keys=Object.keys(changes),from=[...keys,...SAME.filter(c=>!(c in changes))].map(rgb);
  const to=keys.map(k=>Array.from({length:65536},(_,i)=>hex(typeof changes[k]==='function'?changes[k]((i%256+.5)*300/256,(Math.floor(i/256)+.5)*300/256,look):changes[k])));
  const source='data:image/png;base64,'+fs.readFileSync(path.join(SPRITES,skin.cat+look+'.png')).toString('base64');
  const data=await page.evaluate(paint,{source,from,to,fur:Object.keys(skin.fur).length,patches:svg(skin.patches),size:256});
  fs.writeFileSync(path.join(out,id+look+'.png'),Buffer.from(data.split(',')[1],'base64'))}
 console.log('Sprites en '+out);
 await browser.close();
})();
