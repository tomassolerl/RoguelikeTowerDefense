let n=0,auto=false,timer,moreT,ctx,bus,live=[],on=true;const $=q=>document.querySelector(q),BUF={};
document.body.innerHTML=DEFS+`<header><h1></h1><span id="sub"></span></header><div id="page" role="img"></div><footer><button id="prev">Anterior</button><div id="dots">${SC.map((s,i)=>`<button aria-label="Escena ${i+1}">${i+1}</button>`).join('')}</div><button id="snd" aria-pressed="true">Sonido: sí</button><button id="play">Ver seguido</button><button id="next">Siguiente</button></footer>`;
// El navegador no deja sonar nada hasta el primer clic
async function sound(){if(!ctx){ctx=new AudioContext();bus=ctx.createGain();bus.connect(ctx.destination);await Promise.all(Object.keys(SFX).map(async k=>{const b=Uint8Array.from(atob(SFX[k]),c=>c.charCodeAt(0)).buffer;BUF[k]=await ctx.decodeAudioData(b)}))}if(ctx.state!='running')await ctx.resume()}
function plan(c,out,i,at){return CUES[i].q.map(([t,k,v,r])=>{const s=c.createBufferSource(),g=c.createGain();s.buffer=BUF[k];s.playbackRate.value=r;g.gain.value=v;s.connect(g).connect(out);s.start(at+t);return s})}
function hush(){live.forEach(s=>{try{s.stop()}catch(e){}});live=[]}
async function show(i){const me=n=(i+SC.length)%SC.length,s=SC[n];hush();clearTimeout(timer);clearTimeout(moreT);if(ctx||navigator.userActivation?.hasBeenActive)await sound();if(me!=n)return;$('h1').textContent=`${n+1}. ${s.t}`;$('#sub').textContent=s.c;$('#page').setAttribute('aria-label',s.t);$('#page').innerHTML=s.p.map(panel).join("")+`<span id="more">Continuar...</span>`;document.querySelectorAll("#dots button").forEach((b,j)=>b.classList.toggle('on',j==n));hush();clearTimeout(timer);clearTimeout(moreT);if(ctx&&on)live=plan(ctx,bus,n,ctx.currentTime+.02);if(auto)timer=setTimeout(()=>n<SC.length-1?show(n+1):stop(),END*1000);moreT=setTimeout(()=>$("#more").classList.add("on"),MORE*1000)}
function stop(){auto=false;clearTimeout(timer);$('#play').textContent='Ver seguido';$('#play').classList.remove('on')}
$('#prev').onclick=()=>show(n-1);$('#next').onclick=$('#page').onclick=()=>show(n+1);document.querySelectorAll('#dots button').forEach((b,j)=>b.onclick=()=>show(j));
$('#snd').onclick=()=>{on=!on;$('#snd').textContent='Sonido: '+(on?'sí':'no');$('#snd').setAttribute('aria-pressed',on);if(on)show(n);else hush()};
$('#play').onclick=()=>{if(auto)return stop();auto=true;$('#play').textContent='Parar';$('#play').classList.add('on');show(0)};
addEventListener('keydown',e=>{if(e.key=='ArrowRight'||e.key=='Escape')show(n+1);else if(e.key=='ArrowLeft')show(n-1);else if(e.key==' '&&document.activeElement.tagName!='BUTTON'){e.preventDefault();show(n+1)}});
addEventListener('click',e=>{if(e.detail&&e.target.tagName=='BUTTON')e.target.blur()});
show((+location.hash.slice(1)||1)-1);
