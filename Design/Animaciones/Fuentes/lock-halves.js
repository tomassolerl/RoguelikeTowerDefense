// Exporta las dos mitades del candado, partido en zigzag: node lock-halves.js. Necesita Playwright con Chromium.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const root=path.join(__dirname,'../../..'),svg=fs.readFileSync(path.join(root,'Design/Graficos/Fuentes/Interface/Icons/lock.svg'),'utf8');
const crack='18 0 L18 9 L14.5 14 L18 18 L13.5 22 L17.5 26 L15 32',half={lock_left:`M0 0 L${crack} L0 32 Z`,lock_right:`M32 0 L${crack} L32 32 Z`};
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage({viewport:{width:128,height:128}});
 for(const name in half){
  const inside=svg.replace(/^<svg[^>]*>/,'').replace('</svg>','');
  await page.setContent(`<body style="margin:0"><svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 32 32"><clipPath id="c"><path d="${half[name]}"/></clipPath><g clip-path="url(#c)">${inside}<path d="M${crack.replace('18 0 L18 9 L','').replace('L15 32','L15.6 30')}" fill="none" stroke="#2B1D1B" stroke-width="2.4" stroke-linejoin="round"/></g></svg>`);
  await page.screenshot({path:path.join(root,'Assets/KingOfTheStreet/Resources/Sprites/Interface/Icons',name+'.png'),omitBackground:true});
 }
 await browser.close();
})();
