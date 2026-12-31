// Rótulos y piezas del cierre del tráiler. Fondo transparente
const CAP={es:['¡Coloca a tus gatos!','¡Mejóralos!','Cada partida, un mapa nuevo','10 gatos contra 16 jefes','¿Cuánto aguantarás?'],en:['Place your cats!','Upgrade them!','A new map every run','10 cats vs 16 bosses','How long will you last?']};
const plate=(s)=>{const w=s.length*41+190;return `<g transform="translate(960,110) rotate(-1.5)">${[-1,1].map(q=>`<g transform="scale(${q},1)">${p(`M${w/2-30} -34 L${w/2+58} -34 L${w/2+30} 16 L${w/2+58} 66 L${w/2-30} 66 Z`,'#4A2A78',10)}</g>`).join('')}<rect x="${-w/2}" y="-62" width="${w}" height="124" rx="18" fill="#7A45B8" ${S(12)}/><rect x="${-w/2+16}" y="-50" width="${w-32}" height="12" rx="6" fill="#A878DE"/><text y="30" font-family="Lilita" font-size="80" text-anchor="middle" fill="#FFD85C" stroke="${K}" stroke-width="18" stroke-linejoin="round" paint-order="stroke">${s}</text>${spark(-w/2+20,-60,26)}${spark(w/2-30,-58,22)}</g>`};
for(let i=0;i<5;i++)F['cap'+i]={w:1920,h:220,d:t=>plate((t==T.en?CAP.en:CAP.es)[i])};
F.scene={w:1920,h:1080,d:()=>bg(1,0,0)+a('mouse',470,1016,216)+a('mouse',710,1034,186,0,1)+a('bird',848,686,108)+a('sick',1008,854,266)+a('basic',1245,676,420)+a('stone',1478,860,270,1)+a('float',1690,1030,270,1)+a('bowl',1262,1048,220)};
F.logo={w:1920,h:1080,d:()=>logo(430,215,235)};
F.pill={w:1920,h:1080,d:t=>pill(t.t,430,640,58,680)};
F.rib={w:1920,h:1080,d:t=>ribbon(424,768,.9)+seal(822,808,.9,t.c)};
