// Icono de King of the Street. Lienzo de 1024 x 1024. ?v=full | square | small
const K='#2B1D1B',S=w=>`stroke="${K}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;
const el=(x,y,rx,ry,f,w=8)=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${f}" ${w?S(w):''}/>`;
const p=(d,f='none',w=8)=>`<path d="${d}" fill="${f}" ${w?S(w):''}/>`;
const ln=(d,c,w)=>`<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
const F='#F08A2E',D='#C9661C',C='#FFE3B8';
// Cabeza del Gato básico, con cejas decididas y la mirada hacia el ratón
const head=(small)=>{const w=small?11:8,L=small?0:5;return p('M74 84 L67 22 L116 48 Z',F,w)+p('M226 84 L233 22 L184 48 Z',F,w)+p('M82 58 L80 40 L98 50 Z','#F2A7B0',0)+p('M218 58 L220 40 L202 50 Z','#F2A7B0',0)
+el(150,112,91,75,F,w)+(small?'':ln('M130 47 L136 68',D,11)+ln('M150 44 L150 72',D,11)+ln('M170 47 L164 68',D,11))
+el(150,147,44,29,C,0)+[113,187].map(x=>el(x,112,small?22:19,small?27:24,'#fff',small?9:7)+el(x+L,117,small?13:11,small?15:13,K,0)+el(x+L-5,109,small?6:5,small?6:5,'#fff',0)).join('')
+(small?'':ln('M94 79 Q110 76 127 84',K,8)+ln('M206 79 Q190 76 173 84',K,8))
+p('M140 134 L160 134 L150 144 Z','#F08A93',small?6:4)+(small?ln('M134 156 Q150 172 166 156',K,8)+['M34 122 L78 131','M34 153 L77 147','M266 122 L222 131','M266 153 L223 147'].map(d=>ln(d,K,8)).join(''):ln('M128 153 Q141 164 150 148 Q159 164 172 153',K,6)+['M36 124 L75 131','M36 150 L73 145','M264 124 L225 131','M264 150 L227 145'].map(d=>ln(d,K,5)).join(''))};
const crown=(w=8)=>p('M100 44 L88 -26 L122 4 L150 -42 L178 4 L212 -26 L200 44 Q150 28 100 44 Z','#FFC83D',w)+p('M102 40 L99 24 Q150 8 201 24 L198 40 Q150 25 102 40 Z','#E8A21C',0)+p('M100 44 L88 -26 L122 4 L150 -42 L178 4 L212 -26 L200 44 Q150 28 100 44 Z','none',w)
+(w>8?'':[[88,-28],[150,-44],[212,-28]].map(([x,y])=>el(x,y,8,8,'#FFE38A',6)).join('')+el(150,22,8,7,'#E8402F',5));
const paw=(x,r)=>`<g transform="translate(${x},806) rotate(${r})">${el(0,0,78,62,F,26)}${ln('M-24 22 L-24 48 M8 24 L8 52',K,13)}</g>`;
const bowl=()=>p('M270 840 C274 784 336 792 362 768 C400 734 450 764 486 744 C530 722 580 758 616 748 C668 742 684 782 716 790 C752 798 752 820 754 840 Z','#8B5A35',26)+[[400,800],[470,786],[560,788],[634,798]].map(([x,y])=>el(x,y,17,13,'#6A4024',0)).join('')
+p('M214 832 L786 832 L736 1060 L264 1060 Z','#3C86D6',26)+p('M230 846 L770 846 L762 876 L238 876 Z','#66A9EA',0)
+p('M388 938 Q468 870 554 926 L610 890 L602 938 L610 986 L554 950 Q468 1006 388 938 Z','#fff',0)+el(434,930,10,10,'#3C86D6',0);
const mouse=()=>`<g transform="translate(836,944) rotate(-6) scale(1.02)">${el(-62,-84,46,46,'#A87B5D',20)}${el(62,-84,46,46,'#A87B5D',20)}${el(-62,-82,24,24,'#F2A7B0',0)}${el(62,-82,24,24,'#F2A7B0',0)}${el(0,10,100,96,'#A87B5D',20)}${el(-42,-12,23,28,'#fff',11)}${el(28,-12,23,28,'#fff',11)}${el(-51,-8,12,15,K,0)}${el(19,-8,12,15,K,0)}${el(-14,36,18,13,'#F08A93',9)}</g>`;
const rays=()=>{let s='';for(let i=0;i<16;i++){const a=i*Math.PI/8,b=a+Math.PI/16,R=1100;s+=`<path d="M512 520 L${512+R*Math.cos(a)} ${520+R*Math.sin(a)} L${512+R*Math.cos(b)} ${520+R*Math.sin(b)} Z" fill="#fff" opacity=".13"/>`}return s};
function icon(v){const sq=v=='square',sm=v=='small',r=sq?0:210,b=sm?44:26,o=sq?0:b/2+4;
 const art=sm?`<g transform="translate(-13,268) scale(3.5)">${crown(12)}${head(true)}</g>`:`<g transform="translate(75,214) scale(2.92)">${head(false)}${crown()}</g>${bowl()}${paw(300,8)}${paw(700,-8)}${mouse()}`;
 return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024"><defs><radialGradient id="g" cy=".45"><stop offset="0" stop-color="#5FD0C4"/><stop offset="1" stop-color="#1F8F96"/></radialGradient><clipPath id="c"><rect x="${o}" y="${o}" width="${1024-2*o}" height="${1024-2*o}" rx="${r}"/></clipPath></defs><g clip-path="url(#c)"><rect width="1024" height="1024" fill="url(#g)"/>${sm?'':rays()}${art}</g>${sq?'':`<rect x="${o}" y="${o}" width="${1024-2*o}" height="${1024-2*o}" rx="${r}" fill="none" stroke="${K}" stroke-width="${b}"/>`}</svg>`}
