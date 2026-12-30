// Aspecto de cada mejora de los seis gatos nuevos y de las ramas B y C del flotador. Se carga después de cats.js, del que toma los dibujos.
// Cada función recibe el gato inicial y devuelve el de la mejora. El color de la rama va también en los puntos de abajo.
const R='#F25C54',B='#4F9BEA',G='#5CBF4A',Y='#F7C53F';
const star=(x,y,r,f=Y,w=5)=>p([...Array(10)].map((_,i)=>{const a=-Math.PI/2+i*Math.PI/5,q=i%2?r*.45:r;return (i?'L':'M')+(x+q*Math.cos(a)).toFixed(1)+' '+(y+q*Math.sin(a)).toFixed(1)}).join(' ')+' Z',f,w);
const dots=(n,c)=>[...Array(n)].map((_,i)=>el(150+(i-(n-1)/2)*26,286,8.5,8.5,c,5)).join('');
const swap=(s,a,b)=>{if(!s.includes(a))throw new Error('No está: '+a.slice(0,80));return s.replace(a,b)};
const dash=(x,y,a,c='#fff')=>`<g transform="translate(${x},${y}) rotate(${a})">${ln('M0 0 L20 0',K,13)}${ln('M0 0 L20 0',c,6)}</g>`;
const mini=(n,x,y,s,a=0)=>`<g transform="translate(${x},${y}) rotate(${a}) scale(${s}) translate(-150,-150)">${D[n]()}</g>`;
const band=(s,c)=>s.split('#F7C53F').join(c);

// Bolos: la bola cuenta la mejora
const orb=(x,y,r,f,h,deco='')=>el(x,y,r,r,f)+deco+ln(`M${x-r*.6} ${y-r*.3} Q${x-r*.35} ${y-r*.66} ${x-r*.05} ${y-r*.7}`,h,r*.16)+[[.2,-.2],[.5,-.24],[.4,.1]].map(q=>el(x+r*q[0],y+r*q[1],r*.11,r*.11,K,0)).join('');
const red=(x,y,r,d)=>orb(x,y,r,'#C93A2E','#F29A8E',d),blue=(x,y,r,d)=>orb(x,y,r,'#2F7FD0','#A9D4F7',d),green=(x,y,r,d)=>orb(x,y,r,'#3F9A3C','#B5E8A0',d),purple=(x,y,r,d)=>orb(x,y,r,'#7B4FB0','#D3BCF0',d);
const stripe=(x,y,r,c=Y)=>ln(`M${x-r*.82} ${y+r*.25} Q${x} ${y+r*.62} ${x+r*.82} ${y+r*.25}`,c,r*.2);
const swirl=(x,y,r)=>ln(`M${x-r*.1} ${y+r*.35} q${r*.3} ${-r*.12} ${r*.12} ${r*.2} q${-r*.42} ${r*.24} ${-r*.55} ${-r*.16} q${r*.02} ${-r*.6} ${r*.66} ${-r*.5}`,'#F4E6FF',r*.13);
const first=()=>ball(74,214,39);
const bowl=(b,over='')=>s=>swap(s,first(),b)+over;
const quick=dash(8,176,-35)+dash(2,214,0)+dash(8,252,35);
// Puntero: a la izquierda el de siempre; más grande, con mira o con marcador, según la mejora
const old=()=>D.laser().match(/<g transform="rotate\(14 60 214\)">.*?<\/g>/)[0];
const pointer=(o={})=>{const {c='#8C93A8',t='#FF5A4E',s=1,deco=''}=o;return `<g transform="translate(78,224) rotate(14) scale(${s>1.1?.8:.92},${s}) translate(-78,-214)">${p('M12 200 L84 200 L84 228 L12 228 Z',c,7)}${p('M0 203 L14 203 L14 225 L0 225 Z',t,6)}${el(52,200,7,4,Y,4)}${deco}</g>`};
const glow=[K,'#FF8A80'].map((c,i)=>ln('M18 178 L10 168 M10 202 L4 202 M12 228 L6 236',c,i?6:12)).join('');
const sight=p('M26 184 L66 184 L66 196 L26 196 Z','#3A3350',6)+el(26,190,6,9,'#9FE3FF',5);
const gauge=n=>[0,1,2,3].map(i=>p(`M${24+i*14} 222 L${24+i*14} ${216-i*3} L${33+i*14} ${216-i*3} L${33+i*14} 222 Z`,i<n?['#FFD27A','#FFAE5C','#FF8350','#E8402F'][i]:'#5A6078',0)).join('');
const other=o=>`<g transform="translate(300,0) scale(-1,1)">${pointer(o)}</g>`+el(222,226,24,19,C.laser.paw);
const laser=(o,after='',before='')=>s=>before+swap(s,old(),pointer(o))+after;
const lens=(s,c)=>s.split('fill="#FF5A4E" stroke="#2B1D1B" stroke-width="5"').join(`fill="${c}" stroke="#2B1D1B" stroke-width="5"`);
const target=(x,y,r)=>el(x,y,r,r,'#fff',6)+el(x,y,r*.6,r*.6,'#FF5A4E',0)+el(x,y,r*.22,r*.22,'#fff',0);
// Músico: la guitarra, los altavoces y el despertador
const guitar=(s,c)=>swap(s,'#E9A23B',c);
const note=(x,y,s,c=Y,a=0)=>`<g transform="translate(${x},${y}) rotate(${a}) scale(${s}) translate(-150,-150)">${D.note().split(Y).join(c)}</g>`;
const amp=(x,y,s,c)=>`<g transform="translate(${x},${y}) scale(${s})">${p('M-30 -44 L30 -44 L30 44 L-30 44 Z',c,8)}${el(0,14,20,20,'#3A3350',6)}${el(0,14,7,7,'#C9C3E8',0)}${el(0,-24,9,9,'#3A3350',5)}</g>`;
const waves=(x,y,d)=>ln(`M${x} ${y-14} q${10*d} 14 0 28 M${x+14*d} ${y-24} q${16*d} 24 0 48`,K,12)+ln(`M${x} ${y-14} q${10*d} 14 0 28 M${x+14*d} ${y-24} q${16*d} 24 0 48`,'#fff',5);
const clock=(x,y,s,c=G)=>`<g transform="translate(${x},${y}) scale(${s})">${ln('M-20 26 L-28 38 M20 26 L28 38',K,9)}${el(-20,-27,13,10,Y,6)}${el(20,-27,13,10,Y,6)}${el(0,0,32,32,c,8)}${el(0,0,21,21,'#fff',4)}${ln('M0 -13 L0 0 L10 6',K,5)}</g>`;
const ring=ln('M10 176 L0 164 M66 172 L76 160',K,13)+ln('M10 176 L0 164 M66 172 L76 160','#fff',6);
const guitarStar=star(116,246,13,'#fff',4);

// Los gatos que se mueven se encogen para que quepan enteros.
const fit=(s,k,y=0)=>`<g transform="translate(150,${150+y}) scale(${k}) translate(-150,-150)">${s}</g>`;
const both=(d,c,w)=>ln(d,K,w+8)+ln(d,c,w);
const mirror=s=>s+`<g transform="translate(300,0) scale(-1,1)">${s}</g>`;
const spin=(x,y,r,c='#fff',w=6)=>both(`M${x-r*.1} ${y+r*.35} q${r*.3} ${-r*.12} ${r*.12} ${r*.2} q${-r*.42} ${r*.24} ${-r*.55} ${-r*.16} q${r*.02} ${-r*.6} ${r*.66} ${-r*.5} q${r*.7} ${r*.3} ${r*.4} ${r*.9}`,c,w);
const bolt=(x,y,k,c=Y)=>`<g transform="translate(${x},${y}) scale(${k})">${p('M8 -44 L-24 6 L-4 6 L-12 44 L26 -10 L4 -10 L18 -44 Z',c,8)}</g>`;
const drop=(x,y,k,c='#8ADCE8')=>`<g transform="translate(${x},${y}) scale(${k})">${p('M0 -20 Q18 6 12 14 Q0 26 -12 14 Q-18 6 0 -20 Z',c,7)}</g>`;
const crown=(x,y,k,c=Y)=>`<g transform="translate(${x},${y}) scale(${k})">${p('M-46 22 L-52 -22 L-24 -2 L0 -30 L24 -2 L52 -22 L46 22 Q0 10 -46 22 Z',c,8)}</g>`;
// Cometa: cambian la cometa y sus cintas
const sail=(a,b,c,deco='',k=1)=>s=>s.replace(/<g transform="translate\(150,72\)">.*?<\/g>/,`<g transform="translate(150,${72-(k-1)*70}) scale(${k})">${p('M0 -112 L122 -20 L0 82 L-122 -20 Z',a)}${p('M0 -112 L122 -20 L0 -20 Z',b,0)}${p('M0 82 L-122 -20 L0 -20 Z',c,0)}${p('M0 -112 L122 -20 L0 82 L-122 -20 Z M0 -112 L0 82 M-122 -20 L122 -20')}${deco}</g>`);
const bow=(x,y,c)=>p(`M${x} ${y} l-15 -11 l0 22 Z M${x} ${y} l15 -11 l0 22 Z`,c,6);
const ribbon=(n,c,x=28)=>mirror(ln(`M${x} 54 q-22 ${n*14} 0 ${n*28} q18 ${n*12} -4 ${n*26}`,K,7)+[...Array(n)].map((_,i)=>bow(x-(i%2?0:9),82+i*40,c)).join(''));
const pilot=(c,g='#C6F0FF')=>ln('M66 246 Q150 206 234 246',K,20)+ln('M66 246 Q150 206 234 246',c,9)+el(118,226,25,22,g,8)+el(182,226,25,22,g,8)+ln('M106 222 L116 214 M170 222 L180 214','#fff',6);
const gust=(x,y,k=1,c='#fff')=>mirror(both(`M${x} ${y} l${40*k} 0 q18 -2 14 -16 M${x-10} ${y+24} l${34*k} 0`,c,8));
const kite=(sheet,after='',before='')=>s=>before+sheet(s)+after;
// Surfista: la tabla, el agua y la fiesta
const board=(a,b,deco='')=>s=>s.replace('Z" fill="#F7C53F"',`Z" fill="${a}"`).replace('Z" fill="#E8503F" ',`Z" fill="${b}" `).replace(/(<path d="M206 216 Q242)/,deco+'$1');
const foam=k=>mirror(`<g transform="translate(28,262) scale(${k})">${p('M-34 20 C-40 -30 -4 -54 30 -40 C8 -34 2 -10 20 20 Z','#5FC1E9',8)}${ln('M-10 -34 Q10 -46 28 -40','#fff',9)}</g>`);
const eddy=k=>mirror(`<g transform="translate(31,268) scale(${k})">${el(0,0,36,18,'#3E9FD0',8)}${ln('M-18 2 Q0 -14 16 0 Q4 10 -4 2','#fff',6)}</g>`);
const maraca=(x,y,a,c)=>`<g transform="translate(${x},${y}) rotate(${a})">${ln('M0 0 L0 -34',K,15)}${ln('M0 0 L0 -34','#B5753F',7)}${el(0,-52,21,24,c)}${ln('M-13 -52 L13 -52','#fff',6)}</g>`;
const trident=ln('M16 262 L16 96',K,18)+ln('M16 262 L16 96',Y,9)+both('M-10 74 L-10 100 Q16 124 42 100 L42 74 M16 112 L16 62',Y,9);
const lights=c=>ln('M30 40 Q150 -24 270 40',K,6)+[[52,30],[98,12],[150,8],[202,12],[248,30]].map((q,i)=>el(q[0],q[1]+10,11,13,[Y,R,c,B,Y][i],6)).join('');
// OVNI: el casco del platillo, el cañón y las luces
const hull=(a,b,c)=>s=>s.replace('fill="#8E9AB8"',`fill="${a}"`).replace('fill="#C3CCE0"',`fill="${b}"`).replace('fill="#6A7596"',`fill="${c}"`);
const beamer=(c,w)=>p(`M${150-w} 288 L${150+w} 288 L${150+w*.6} 308 L${150-w*.6} 308 Z`,c,7);
const fins=c=>mirror(p('M2 210 L-14 158 L34 196 Z',c));
const radar=(x,y,k,c)=>`<g transform="translate(${x},${y}) scale(${k}) rotate(-20)">${ln('M0 0 L0 40',K,14)}${ln('M0 0 L0 40','#C3CCE0',6)}${p('M-38 -14 Q0 40 38 -14 Z','#F1F3F8')}${el(0,-14,38,10,c,7)}${el(0,-38,8,8,Y,6)}</g>`;
// Flotador: sus dibujos no tienen fuente en SVG. Se parte del de la mejora 2, sin los puntos de abajo.
const PIC=n=>`<image href="../../../Assets/KingOfTheStreet/Resources/Sprites/${n}.png" width="300" height="300"/>`;
const floater=`<clipPath id="up"><rect width="300" height="262"/></clipPath><clipPath id="down"><rect y="262" width="300" height="38"/></clipPath><g clip-path="url(#up)">${PIC('float_cat_2')}</g><g clip-path="url(#down)">${PIC('float_cat')}</g>`;
const paw=el(103,194,19,18,'#F3EFE8',7);
const squirt=(k,c,tank='')=>`<g transform="translate(74,186) scale(${k}) rotate(8)">${p('M34 4 L50 46 L26 50 L10 6 Z',c)}${tank}${p('M-46 -26 L44 -26 L48 8 L-46 8 Z',c)}${p('M-66 -20 L-46 -20 L-46 0 L-66 0 Z',Y,7)}${ln('M-30 -12 L24 -12','#CFE6FF',7)}</g>`;
const tankOf=p('M-14 -30 C-34 -78 44 -78 28 -30 Z','#8ADCE8')+ln('M-4 -46 Q0 -60 10 -60','#fff',6);
const spray=(n)=>[[14,150,.7],[4,184,.55],[20,118,.5]].slice(0,n).map(q=>drop(...q)).join('');
const bucket=(k,c)=>`<g transform="translate(58,176) scale(${k}) rotate(-14)">${ln('M-34 -20 Q0 -66 34 -20',K,8)}${p('M-38 -22 L38 -22 L28 40 Q0 50 -28 40 Z',c)}${el(0,-22,38,12,'#8ADCE8')}${ln('M-20 -24 Q-8 -30 4 -24','#fff',5)}</g>`;

const UPGRADES={
 bowling_cat:{base:'bowl',looks:{
  1:bowl(first(),quick),
  2:bowl(red(70,208,46,stripe(70,208,46)),quick),
  '3a':bowl(purple(70,208,46,swirl(70,208,46))),
  '4a':bowl(purple(66,202,53,swirl(66,202,53))),
  '5a':s=>band(bowl(purple(66,202,53,swirl(66,202,53)))(s),'#B58BE8')+ln('M62 40 Q150 -8 238 40',K,9)+star(62,42,17)+star(150,17,17)+star(238,42,17),
  '3b':bowl(red(70,208,44,stripe(70,208,44)),blue(236,212,40)+el(212,244,24,18,C.bowl.paw)),
  '4b':bowl(red(70,208,44,stripe(70,208,44)),blue(236,212,40)+el(212,244,24,18,C.bowl.paw)+quick+dash(272,170,-145)+dash(296,206,180)),
  '5b':s=>bowl(red(70,208,44,stripe(70,208,44)),blue(236,212,40)+el(212,244,24,18,C.bowl.paw)+quick+orb(150,34,32,Y,'#FFF3C4'))(s),
  '3c':bowl(green(70,208,46,stripe(70,208,46,'#fff'))),
  '4c':bowl(green(66,202,53,stripe(66,202,53)),star(66,222,14)),
  '5c':s=>band(bowl(orb(66,202,53,'#F2B32C','#FFF3C4',''),star(62,222,15,'#fff'))(s),'#7FD66B')+pin(236,214,1)+pin(272,226,.9)+el(212,246,24,18,C.bowl.paw)+p('M104 40 L98 2 L126 20 L150 -6 L174 20 L202 2 L196 40 Q150 26 104 40 Z',Y,7)}},
 laser_cat:{base:'laser',looks:{
  1:laser({s:1.12},glow),
  2:laser({s:1.12,deco:sight},glow),
  '3a':laser({s:1.18,c:'#C9CFDF',deco:gauge(2)+sight}),
  '4a':laser({s:1.26,c:'#C9CFDF',t:'#FFAE5C',deco:gauge(3)+sight},glow),
  '5a':s=>lens(laser({s:1.3,c:'#C9CFDF',t:'#FFD27A',deco:gauge(4)+sight},glow+star(20,140,16,'#FF8350')+star(276,140,16,'#FF8350'))(s),'#FFB13D')+p('M108 40 Q96 14 116 -2 Q118 14 130 16 Q132 -4 152 -10 Q150 8 166 14 Q172 2 184 -2 Q196 22 188 40 Q150 26 108 40 Z','#FF8350',7),
  '3b':laser({s:1.05,c:B},other({s:1.05,c:B})),
  '4b':laser({s:1.2,c:B,deco:sight},glow+other({s:1.2,c:B,deco:sight})),
  '5b':s=>lens(laser({s:1.2,c:B,deco:sight},glow+other({s:1.2,c:B,deco:sight}))(s),'#7CC4FF')+ln('M62 66 Q150 24 238 66',K,24)+ln('M62 66 Q150 24 238 66',B,11)+`<g transform="translate(150,38) rotate(90) scale(.62,.8) translate(-46,-214)">${p('M12 198 L84 198 L84 230 L12 230 Z',B,8)}${p('M-4 202 L14 202 L14 226 L-4 226 Z','#FF5A4E',7)}</g>`,
  '3c':laser({s:1.12,c:G,deco:sight},target(28,150,17)),
  '4c':laser({s:1.26,c:G,deco:sight},glow+target(26,146,21)),
  '5c':s=>laser({s:1.26,c:'#F2B32C',deco:sight},glow+target(26,146,21))(s)+p('M58 74 Q62 8 150 4 Q238 8 242 74 Q150 30 58 74 Z',G)+target(150,32,18)}},
 music_cat:{base:'music',looks:{
  1:s=>s+note(34,190,.24),
  2:s=>amp(38,232,.8,'#7B4FB0')+s+note(34,166,.24),
  '3a':s=>guitar(s,'#E8503F')+guitarStar+note(34,186,.27,R),
  '4a':s=>guitar(s,'#E8503F')+guitarStar+note(30,180,.29,R,-10)+note(276,236,.24,R,10)+waves(48,226,-1),
  '5a':s=>guitar(s,'#F2B32C').split('#7B4FB0').join('#E8503F')+star(116,246,13,'#E8503F',4)+note(30,184,.3,R,-10)+note(276,238,.25,R,10)+p('M80 108 L70 90 L92 96 L108 74 L124 96 L146 92 L134 110 L142 130 L110 124 L80 132 Z',Y,6)+p('M220 108 L230 90 L208 96 L192 74 L176 96 L154 92 L166 110 L158 130 L190 124 L220 132 Z',Y,6)+ln('M142 104 L158 104',K,7)+el(110,107,13,11,'#3A3350',0)+el(190,107,13,11,'#3A3350',0),
  '3b':s=>amp(40,222,1,B)+s,
  '4b':s=>amp(40,222,1,B)+amp(264,232,.86,B)+s+waves(26,152,-1),
  '5b':s=>amp(36,236,.8,B)+amp(36,172,.7,B)+amp(268,240,.75,B)+s.split('#7B4FB0').join(B)+ln('M150 18 L150 2',K,9)+el(150,-1,9,9,R,6)+note(272,190,.2),
  '3c':s=>s+clock(38,206,.9),
  '4c':s=>s+clock(38,212,1)+ring+note(276,236,.24,'#A8E695',10),
  '5c':s=>s.split('#7B4FB0').join(G)+clock(38,212,1)+ring+note(276,236,.24,'#A8E695',10)+star(150,20,26)+star(94,34,15)+star(206,34,15)}},
 kite_cat:{draw:s=>fit(s,.56,-38),base:'kite',looks:{
  1:kite(s=>s,ribbon(2,Y)),
  2:kite(s=>s,ribbon(2,Y)+pilot('#B5753F')),
  '3a':kite(sail('#E8503F','#FF8A7A','#C93A2E',ln('M-60 -20 L40 -74 M-60 -2 L62 -44','#fff',11)),pilot(R)),
  '4a':kite(sail('#E8503F','#FF8A7A','#C93A2E',ln('M-60 -20 L40 -74 M-60 -2 L62 -44','#fff',11)),pilot(R)+gust(-40,196)),
  '5a':kite(sail('#F2B32C','#FFE08A','#E8503F',bolt(0,-16,1.15,'#fff')),pilot(R,'#FFE08A')+gust(-46,190,1.2),mirror(p('M60 40 L-46 -16 L-28 24 L-58 30 L-22 58 L-40 78 L50 84 Z','#fff'))),
  '3b':kite(sail('#4F9BEA','#A9D4F7','#2F6FC0'),ribbon(3,B)+pilot('#B5753F')),
  '4b':kite(sail('#4F9BEA','#A9D4F7','#2F6FC0',star(0,-18,30)),ribbon(5,B)+pilot(B)),
  '5b':kite(sail('#4F9BEA','#A9D4F7','#2F6FC0',star(0,-18,34)),ribbon(6,Y,14)+pilot(B,'#A9D4F7'),`<g transform="translate(150,64) rotate(45)">${p('M-104 -104 L104 -104 L104 104 L-104 104 Z','#2F6FC0')}${p('M-86 -86 L86 -86 L86 86 L-86 86 Z','#CFE6FF',0)}</g>`),
  '3c':kite(sail('#5CBF4A','#A8E695','#3F9A3C',spin(0,-22,46)),ribbon(2,G)+pilot('#B5753F')),
  '4c':kite(sail('#5CBF4A','#A8E695','#3F9A3C',spin(0,-22,56,Y)),ribbon(2,G)+pilot(G)+mirror(spin(-8,250,40))),
  '5c':kite(sail('#5CBF4A','#F7C53F','#3F9A3C',spin(0,-22,58)),pilot(G,'#FFE08A')+mirror(spin(-14,190,40))+mirror(spin(-4,290,48,'#CFF5C4')),el(150,430,150,34,'#E9FFE2',8)+el(150,392,176,34,'#CFF5C4',8))}},
 surf_cat:{draw:s=>fit(s,.86,-4),base:'surf',looks:{
  1:s=>s+dash(-8,206,20)+dash(-14,232,0)+dash(284,178,-10),
  2:s=>board('#F7C53F','#2F9BD8')(s)+star(60,264,13,'#fff',4)+star(240,262,13,'#fff',4)+dash(-8,206,20)+dash(-14,232,0),
  '3a':s=>board('#E8503F','#FFE08A')(s)+foam(.8),
  '4a':s=>board('#E8503F','#FFE08A')(s)+star(150,264,14,'#fff',4)+foam(1.15),
  '5a':s=>`<g transform="translate(82,-24) scale(.82)">${SPRITES.big_wave}</g>`+board('#F2B32C','#E8503F')(s)+foam(1.15)+crown(150,24,.8),
  '3b':s=>board('#4F9BEA','#CFE6FF')(s)+eddy(.9),
  '4b':s=>board('#4F9BEA','#CFE6FF')(s)+star(150,264,14,Y,4)+eddy(1.25),
  '5b':s=>board('#2F6FC0','#F7C53F')(s)+trident+el(26,190,19,17,C.surf.paw)+eddy(1.25)+crown(150,24,.8),
  '3c':s=>board('#5CBF4A','#FFE08A')(s)+maraca(28,186,-18,R)+el(28,186,18,17,C.surf.paw),
  '4c':s=>board('#5CBF4A','#FFE08A')(s)+maraca(28,186,-18,R)+el(28,186,18,17,C.surf.paw)+maraca(268,212,24,Y)+el(266,214,18,17,C.surf.paw)+note(12,96,.24,G),
  '5c':s=>board('#5CBF4A','#FF7FA8')(s)+maraca(28,186,-18,R)+el(28,186,18,17,C.surf.paw)+maraca(268,212,24,Y)+el(266,214,18,17,C.surf.paw)+lights(G)+note(12,96,.24,G)+note(290,108,.24,R,12)}},
 ufo_cat:{draw:s=>fit(s,.84,-14),base:'ufo',looks:{
  1:s=>s+mirror(dash(-8,168,20)+dash(-10,274,-20)),
  2:s=>fins('#FF6FA0')+s+mirror(dash(-10,274,-20)),
  '3a':s=>hull('#E8503F','#FFB3A8','#A8362B')(s)+beamer(Y,34),
  '4a':s=>fins(Y)+hull('#E8503F','#FFB3A8','#A8362B')(s)+beamer(Y,42)+mirror(bolt(14,112,.75)),
  '5a':s=>fins('#E8503F')+hull('#F2B32C','#FFF0B8','#E8503F')(s)+beamer('#E8503F',48)+mirror(bolt(10,104,1.05,'#FF8350')),
  '3b':s=>hull('#4F9BEA','#CFE6FF','#2F6FC0')(s)+mirror(el(14,150,17,17,'#7BE06A',7)+el(14,150,5,5,'#fff',0)),
  '4b':s=>hull('#4F9BEA','#CFE6FF','#2F6FC0')(s)+mirror(el(14,150,17,17,'#7BE06A',7)+el(14,150,5,5,'#fff',0)+el(30,98,14,14,Y,7)+el(30,98,4,4,'#fff',0)),
  '5b':s=>hull('#2F6FC0','#A9D4F7','#F2B32C')(s)+mini('ufo',14,96,.34,-10)+mini('ufo',286,96,.34,10)+beamer('#7BE06A',46),
  '3c':s=>radar(34,142,.95,'#5CBF4A')+hull('#5CBF4A','#D3F5C8','#3F8F35')(s),
  '4c':s=>mirror(radar(34,142,.95,'#5CBF4A'))+hull('#5CBF4A','#D3F5C8','#3F8F35')(s)+star(150,248,20),
  '5c':s=>mirror(radar(30,142,.95,'#F7C53F'))+p('M26 250 Q150 216 274 250 L244 300 Q150 316 56 300 Z','#3F8F35')+[88,129,171,212].map(x=>el(x,288,9,8,Y,5)).join('')+hull('#5CBF4A','#D3F5C8','#3F8F35')(s)+star(150,246,20)+crown(150,18,.7)}},
 float_cat:{looks:{
  '3b':s=>s+squirt(.95,B)+paw+spray(1),
  '4b':s=>s+squirt(1.1,B,tankOf)+paw+spray(2),
  '5b':s=>s+p('M62 74 Q66 -4 150 -6 Q234 -4 238 74 Q150 38 62 74 Z',B)+star(150,26,17)+squirt(1.2,'#F2B32C',tankOf)+paw+ln('M4 156 L-10 153',K,26)+ln('M4 156 L-10 153','#5FC1E9',14),
  '3c':s=>s+bucket(.9,G)+paw,
  '4c':s=>s+bucket(1.08,Y)+paw+drop(12,120,.7)+drop(40,96,.55),
  '5c':s=>`<g transform="translate(92,-8) scale(.7)">${SPRITES.big_wave}</g>`+s+bucket(1.08,Y)+paw+crown(150,24,.85)+drop(12,120,.7)}}};
const COLOR={'':Y,a:R,b:B,c:G};
// Todos los sprites: nombre del archivo y dibujo, en 300 x 300
const SPRITES={};
SPRITES.big_wave=p('M14 262 C10 150 66 40 176 36 C250 34 286 82 276 122 C262 96 226 92 208 116 C186 146 214 198 288 262 Z','#3E9FD0')+p('M40 256 C44 160 92 78 166 66 C130 110 130 190 196 256 Z','#8ADCE8',0)+ln('M176 40 C240 36 282 78 274 118','#fff',16)+[[150,30,15],[206,24,12],[250,44,13],[284,84,11]].map(q=>el(q[0],q[1],q[2],q[2],'#fff',6)).join('')+ln('M30 262 L280 262','#fff',10);
for(const [id,cat] of Object.entries(UPGRADES)){
 const draw=cat.draw||(s=>s),plain=cat.base?D[cat.base]():floater;
 // El dibujo inicial del flotador ya está en el juego y no cambia.
 if(cat.base)SPRITES[id]=draw(plain);
 for(const [u,look] of Object.entries(cat.looks))SPRITES[id+'_'+u]=draw(look(plain))+dots(+u[0],COLOR[u.slice(1)]);
}
SPRITES.bowling_ball=D.ball();
SPRITES.music_note=D.note();
// El rayo: el juego lo estira a lo largo, así que llega a los dos bordes.
SPRITES.laser_beam=[["#FF5A4E",90,.28],["#FF5A4E",44,1],["#FFE1DD",15,1]].map(q=>`<rect x="0" y="${150-q[1]/2}" width="300" height="${q[1]}" fill="${q[0]}" opacity="${q[2]}"/>`).join("");
SPRITES.laser_dot=el(150,150,110,110,'#FF5A4E',22)+el(150,150,46,46,'#FFE1DD',0);
// Las bases de los gatos que se mueven (0.6.5).
SPRITES.kite_base=D.kiteBase();
SPRITES.surf_base=D.surfBase();
SPRITES.ufo_base=D.ufoBase();
// El hilo y el chorro también se estiran a lo largo.
SPRITES.kite_thread=`<rect x="0" y="100" width="300" height="100" fill="${K}"/><rect x="0" y="130" width="300" height="40" fill="#FFF3D6"/>`;
SPRITES.water_jet=[["#2F9BD8",110,.45],["#5FC1E9",74,1],["#E4F7FF",24,1]].map(q=>`<rect x="0" y="${150-q[1]/2}" width="300" height="${q[1]}" fill="${q[0]}" opacity="${q[2]}"/>`).join('');
SPRITES.ufo_beam=`<path d="M112 0 L188 0 L296 268 Q150 310 4 268 Z" fill="rgba(150,245,130,.75)" stroke="rgba(235,255,225,1)" stroke-width="6"/>`;
SPRITES.way_mark=`<rect x="20" y="105" width="260" height="90" rx="45" fill="${K}" opacity=".45"/><rect x="42" y="125" width="216" height="50" rx="25" fill="#fff"/>`;
SPRITES.way_center=el(150,150,124,124,'#FFF3D6',18)+[0,90,180,270].map(a=>`<path transform="rotate(${a} 150 150)" d="M150 46 L184 90 L163 90 L163 150 L137 150 L137 90 L116 90 Z" fill="${K}"/>`).join('');
