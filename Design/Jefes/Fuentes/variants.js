// Variantes de los jefes para el modo infinito, con la sartén y la cinta que ya llevan los ratones. Solo para exportar los
// sprites. Cada una: sartén en [x, y, tamaño, giro] y cinta en [de, curva, a], donde salen los cabos.
const pan=(x,y,s,a)=>`<g transform="translate(${x},${y}) rotate(${a}) scale(${s})">${ln('M-44 -2 L-78 -14',K,17)+ln('M-46 -3 L-76 -13','#8A5A3C',6)+p('M-40 0 Q-36 -40 0 -40 Q36 -40 40 0 Z','#AEB9C6',7)+ln('M-20 -20 Q-14 -30 -2 -31','#E9EFF5',6)+p('M-48 -3 L48 -3 L48 9 L-48 9 Z','#8794A5',7)}</g>`;
const tape=(d,x,y,s=1)=>`<g transform="translate(${x},${y}) scale(${s})">${p('M0 -5 L-62 -20 L-50 -4 L-66 12 L0 9 Z','#E8402F',7)}</g>`+ln(d,K,28)+ln(d,'#E8402F',14);
const speed=(x,ys)=>ys.map((y,i)=>ln(`M${x} ${y} L${x+(i%2?30:46)} ${y}`,'#8C8586',8)).join('');
const V={
 robot_vacuum:{tough:()=>pan(150,64,1.15,-4),fast:()=>speed(-16,[108,136,222])+tape('M78 100 Q150 66 222 100',78,100)},
 poodle:{tough:()=>pan(206,38,.95,8),fast:()=>speed(-14,[170,200,240])+tape('M176 76 Q214 62 256 76',176,76,.8)},
 mop:{tough:()=>pan(170,86,1.35,0),fast:()=>speed(-12,[120,150,215])+tape('M112 134 Q172 122 230 134',112,134)},
 toy_car:{tough:()=>pan(162,82,1.35,0),fast:()=>speed(-34,[156,186,216])+tape('M90 108 Q150 94 218 112',90,108)}};
// Lo que ocupa cada dibujo se encaja en el lienzo de 256 × 256 de los sprites.
const BOX={poodle:[4,-10,300,310],mop:[-40,-66,366,366],toy_car:[-22,-24,330,322],robot_vacuum:[0,0,300,300]};
