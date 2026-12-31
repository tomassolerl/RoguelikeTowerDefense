// Cinta con el género y sello de los gatos. Unidades de la cinta: 760 × 92
T.es.c=['¡Con','gatos!'];T.en.c=['With','cats!'];delete T.es.s;delete T.en.s;
const pw=(x,y,k,r)=>`<g transform="translate(${x},${y}) rotate(${r}) scale(${k})" fill="#FFD85C"><ellipse cx="0" cy="12" rx="17" ry="14"/><ellipse cx="-21" cy="-4" rx="7" ry="9"/><ellipse cx="-8" cy="-16" rx="7" ry="10"/><ellipse cx="8" cy="-16" rx="7" ry="10"/><ellipse cx="21" cy="-4" rx="7" ry="9"/></g>`;
const spark=(x,y,r)=>`<path d="M${x} ${y-r} Q${x} ${y} ${x+r} ${y} Q${x} ${y} ${x} ${y+r} Q${x} ${y} ${x-r} ${y} Q${x} ${y} ${x} ${y-r} Z" fill="#fff"/>`;
const ribbon=(x,y,k)=>`<g transform="translate(${x},${y}) scale(${k}) rotate(-2)">`
 +[-1,1].map(s=>`<g transform="scale(${s},1)">${p('M330 -26 L432 -26 L404 14 L432 54 L330 54 Z','#4A2A78',9)}${p('M330 46 L372 46 L330 66 Z','#2B1547',7)}</g>`).join('')
 +`<rect x="-372" y="-46" width="744" height="92" rx="12" fill="#7A45B8" ${S(10)}/><rect x="-360" y="-37" width="720" height="10" rx="5" fill="#A878DE"/>${ln('M-352 33 L352 33','#5C3192',5)}`
 +`<g font-family="Lilita" stroke="${K}" stroke-linejoin="round" paint-order="stroke"><text x="-300" y="17" font-size="44" textLength="292" lengthAdjust="spacingAndGlyphs" fill="#fff" stroke-width="10">Tower defense</text><text x="8" y="21" font-size="58" textLength="292" lengthAdjust="spacingAndGlyphs" fill="#FFD85C" stroke-width="13">ROGUELIKE</text></g>`
 +pw(-334,2,.72,-14)+pw(334,2,.72,14)+spark(-6,-46,17)+spark(300,-44,14)+spark(-318,44,12)+`</g>`;
const seal=(x,y,k,c)=>{let d='';for(let i=0;i<28;i++){const a=i*Math.PI/14,r=i%2?62:76;d+=(i?'L':'M')+(r*Math.cos(a)).toFixed(1)+' '+(r*Math.sin(a)).toFixed(1)}
 return `<g transform="translate(${x},${y}) scale(${k}) rotate(10)">${p(d+'Z','#FFD85C',9)}<circle r="52" fill="none" stroke="#E0A62B" stroke-width="4"/><g font-family="Lilita" font-size="33" text-anchor="middle" fill="${K}"><text y="-2">${c[0]}</text><text y="28">${c[1]}</text></g></g>`};
