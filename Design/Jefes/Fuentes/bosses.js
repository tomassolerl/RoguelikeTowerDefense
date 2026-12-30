for(const k in S)delete S[k];
const fluff=(x,y,r,n,f,w=8)=>{let d='';for(let i=0;i<=n;i++){const a=i/n*Math.PI*2-.3,px=(x+r*Math.cos(a)).toFixed(1),py=(y+r*Math.sin(a)).toFixed(1),q=(r*Math.PI/n*1.12).toFixed(1);d+=i?`A${q} ${q} 0 0 1 ${px} ${py}`:`M${px} ${py}`}return p(d+'Z',f,w)};
const eye=(x,y,rx=17,ry=21)=>el(x,y,rx,ry,'#fff',7)+el(x+4,y+4,9,10,K,0)+el(x+1,y-1,4,4,'#fff',0);
const brow=d=>ln(d,K,12);
D.poodle=()=>{const W='#FFF8F4',P='#F2B3C4';return el(150,284,118,14,'rgba(43,29,27,.22)',0)
 +ln('M62 168 Q34 140 40 104',K,24)+ln('M62 168 Q34 140 40 104',P,10)+fluff(38,86,24,7,W)
 +[[98,'#DB95A9'],[196,'#DB95A9']].map(q=>ln(`M${q[0]} 200 L${q[0]} 262`,K,28)+ln(`M${q[0]} 200 L${q[0]} 262`,q[1],13)).join('')
 +p('M52 178 Q56 136 118 138 L200 140 Q226 168 204 212 Q160 232 92 222 Q54 214 52 178 Z',P)
 +[74,174].map(x=>ln(`M${x} 206 L${x} 262`,K,30)+ln(`M${x} 206 L${x} 262`,P,15)).join('')
 +[98,196].map(x=>fluff(x,256,18,7,'#EADFDB',7)).join('')+[74,174].map(x=>fluff(x,258,21,7,W,7)+el(x+6,280,19,9,P,6)).join('')
 +fluff(82,182,38,9,W)+fluff(188,176,46,10,W)
 +p('M168 96 Q170 56 212 56 Q250 58 254 92 Q292 96 294 116 Q292 138 254 138 Q236 152 206 148 Q170 142 168 96 Z',P)
 +el(289,106,13,11,K,0)+ln('M256 128 Q270 132 280 124',K,6)
 +eye(214,100,15,19)+eye(248,98,14,18)+brow('M196 72 L222 84')+brow('M264 70 L244 82')
 +fluff(206,40,36,9,W)+fluff(160,112,31,8,W)
 +p('M176 26 L146 10 L148 46 Z','#E8402F',7)+p('M176 26 L206 8 L206 46 Z','#E8402F',7)+el(176,28,10,10,'#E8402F',6)
 +ln('M176 156 Q206 170 236 154',K,20)+ln('M176 156 Q206 170 236 154','#E8402F',8)+el(210,172,9,9,'#F7C53F',6)};
D.mop=()=>{const W='#F6EFDF',T='#7CCBD6';return p('M-6 272 Q10 246 60 256 Q150 240 244 256 Q300 250 306 274 Q290 298 150 298 Q10 298 -6 272 Z','#7CC6EC',7)+ln('M24 276 L60 278 M236 282 L272 278','#fff',7)
 +ln('M172 84 L206 -52',K,28)+ln('M172 84 L206 -52','#E8503F',13)+ln('M203 -42 L206 -52','#F7C53F',13)
 +p('M130 108 Q84 150 40 236 Q30 270 62 270 Q78 280 92 268 Q108 284 126 270 Q144 286 162 270 Q180 284 196 268 Q214 280 230 266 Q262 268 258 236 Q246 150 212 108 Z',W)
 +p('M126 124 Q92 172 78 262 L98 262 Q110 176 146 124 Z',T,0)+p('M206 124 Q232 180 238 252 L218 262 Q214 176 190 124 Z',T,0)
 +['M118 128 Q74 186 66 262','M142 124 Q104 190 96 262','M160 200 L148 264','M184 200 L190 262','M200 124 Q220 190 222 260'].map(d=>ln(d,K,5)).join('')
 +p('M118 84 L218 84 Q230 86 228 106 Q226 126 212 126 L126 126 Q112 124 110 104 Q110 86 118 84 Z','#2F9BD8')+ln('M126 98 L206 98','#8CD3F4',7)
 +eye(148,176,20,25)+eye(200,176,20,25)+brow('M122 138 L160 154')+brow('M226 138 L188 154')+ln('M158 222 Q176 210 194 222',K,8)
 +el(28,204,13,13,'rgba(200,238,255,.9)',5)+el(282,212,17,17,'rgba(200,238,255,.9)',5)+el(270,176,9,9,'rgba(200,238,255,.9)',5)};
D.car=()=>{const B='#3A7FD5';return el(150,280,146,15,'rgba(43,29,27,.22)',0)
 +ln('M58 140 L34 8',K,9)+el(34,4,13,13,'#F7C53F',7)+ln('M2 -18 Q-14 4 2 26 M66 -18 Q82 4 66 26','#F7C53F',8)
 +ln('M84 236 L84 200 M222 236 L222 200',K,20)
 +p('M4 216 L10 160 Q20 142 62 140 L96 90 Q104 80 122 80 L190 82 Q206 84 214 98 L232 138 Q288 144 298 180 L298 214 Q296 224 282 224 L20 226 Q4 226 4 216 Z',B)
 +p('M10 188 L298 188 L298 206 L6 208 Z','#F7C53F',0)+p('M4 216 L10 160 Q20 142 62 140 L96 90 Q104 80 122 80 L190 82 Q206 84 214 98 L232 138 Q288 144 298 180 L298 214 Q296 224 282 224 L20 226 Q4 226 4 216 Z')
 +p('M84 138 L112 98 L146 98 L146 138 Z','#BFEAFF',7)+p('M162 98 L190 98 Q198 100 202 110 L212 138 L162 138 Z','#BFEAFF',7)+ln('M108 126 L122 106','#fff',7)
 +p('M-4 112 L52 112 L52 126 L-4 126 Z','#E8402F',7)+ln('M12 126 L18 150 M40 126 L42 146',K,8)
 +eye(238,168,17,21)+eye(278,170,15,20)+brow('M216 136 L250 152')+brow('M300 140 L272 154')+ln('M250 208 Q266 200 284 208',K,7)
 +[72,224].map(x=>el(x,238,44,44,'#4A4652')+el(x,238,21,21,'#F7C53F',7)+el(x,238,6,6,K,0)+[0,60,120,180,240,300].map(a=>`<path transform="rotate(${a} ${x} 238)" d="M${x-7} 201 L${x+7} 201" stroke="${K}" stroke-width="8" stroke-linecap="round"/>`).join('')).join('')};
const cell=(x,y,c='255,255,255')=>`<rect x="${x-58}" y="${y-58}" width="116" height="116" rx="16" fill="rgba(${c},.22)" stroke="rgba(${c},.95)" stroke-width="5" stroke-dasharray="16 12"/>`;
const bar=(x,y,w,m)=>`<div style="position:absolute;left:${x}px;top:${y}px;width:${w}px;height:26px;background:#FFF3D6;border:5px solid ${K};border-radius:18px"></div>`+m.map(q=>`<div style="position:absolute;left:${x+w*q-12}px;top:${y-9}px;width:44px;height:44px;border-radius:50%;background:#E8402F;border:5px solid ${K};box-sizing:border-box"></div>`).join('');
Object.assign(S,{
 poodle:{n:'Caniche',z:'Fase 1 · Jefe',col:'#F7C3D2',t:'En dos momentos al azar pega un acelerón de medio segundo.',g:'house',hero:450,hy:455,s:()=>road('house',330)+im('plant',860,560,150)+im('basic_cat_2',250,520,135)+im('stone_cat_2',560,540,135)+im('mouse',930,335,105)+svg('poodle',150,300,185,'opacity:.25')+svg('poodle',300,300,185,'opacity:.45')+over([[250,-34],[190,0],[235,36]].map(q=>ln(`M${q[0]+120} ${320+q[1]} l110 0`,'#fff',10)).join(''))+svg('poodle',610,290,215)+tag('Acelerón: 0,5 segundos',500,110)+bar(150,730,660,[.32,.71])+tag('Inicio',90,745)+tag('Comida',895,745)+tag('Dos acelerones por camino, al azar',490,820,'#E8402F','#fff')},
 mop:{n:'Fregona',z:'Fase 1 · Jefe',col:'#A9DDE8',t:'Al pasar, puede empujar a los gatos de al lado a otra casilla junto al camino.',g:'house',hero:430,hy:460,s:()=>road('house',330)+over([116,244,372,500,628,756,884].map(x=>cell(x,474)).join('')+p('M-20 322 Q120 300 280 318 Q420 306 520 322 L520 362 Q380 376 240 360 Q100 374 -20 360 Z','rgba(124,198,236,.75)',0))+im('mouse',860,335,105)+im('basic_cat_2',372,474,130,'opacity:.35')+im('sick_cat_1',116,474,130)+im('stone_cat_2',884,474,130)+over(track('M382 550 Q500 680 618 560')+arrow(620,560,-52))+im('basic_cat_2',628,474,130)+svg('mop',470,285,215)+tag('Un 25 % para cada gato que tenga al lado',500,95)+tag('Estaba aquí',290,610)+tag('Acaba aquí',745,610)+im('armchair',870,760,150)},
 car:{n:'Coche teledirigido',z:'Fase 1 · Jefe',col:'#A9C9F2',t:'Mientras recorre el camino, puede dormir hasta a la mitad de tus gatos.',g:'house',hero:430,hy:450,s:()=>road('house',330)+over([210,300,390].map((r,i)=>`<circle cx="480" cy="330" r="${r}" fill="none" stroke="#F7C53F" stroke-width="9" stroke-opacity="${.95-i*.25}" stroke-dasharray="34 26" stroke-linecap="round"/>`).join(''))+im('mouse',880,335,105)+im('basic_cat_2',150,510,135,'filter:brightness(.82)')+im('sleep',150,420,95)+im('stone_cat_2',400,600,135)+im('sick_cat_1',640,560,135,'filter:brightness(.82)')+im('sleep',640,470,95)+im('basic_cat_1',860,600,135)+svg('car',480,290,215)+tag('Como mucho, la mitad de los gatos',500,95)+tag('Dormido',150,610)+tag('Despierto',400,700)+tag('Dormido',640,660)+tag('Despierto',860,700)+tag('Cada gato, una sola vez por oleada',500,820,'#2468AE','#fff')}});
function sheetB(){const c=[['Robot aspirador','El más lento y con más vida','#C9D2DE',im('robot_vacuum',208,250,330)],['Caniche','Acelera dos veces, al azar','#F7C3D2',svg('poodle',208,250,300)],['Fregona','Cambia gatos de sitio','#A9DDE8',svg('mop',208,280,280)],['Coche teledirigido','Duerme a los gatos','#A9C9F2',svg('car',208,250,290)]];return css+`<div style="width:1800px;height:720px;background:#354062;display:grid;grid-template-columns:repeat(4,1fr);gap:20px;padding:24px;box-sizing:border-box">${c.map(q=>`<div style="position:relative;background:${q[2]};border:6px solid ${K};border-radius:26px;overflow:hidden">${q[3]}<div style="position:absolute;left:0;right:0;bottom:0;background:#FFF3D6;border-top:6px solid ${K};padding:16px 8px;text-align:center"><div style="font:40px L">${q[0]}</div><div style="font:25px N">${q[1]}</div></div></div>`).join('')}</div>`}
