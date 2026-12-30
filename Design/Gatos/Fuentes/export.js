// Exporta los sprites de los gatos nuevos a la carpeta del juego: node export.js [carpeta]
// Necesita Playwright con Chromium. Abre upgrades.html, que carga cats.js y upgrades.js.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const out=process.argv[2]||path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage({viewport:{width:256,height:256}});
 page.on('pageerror',e=>{console.error(e.message);process.exit(1)});
 await page.goto('file://'+path.join(__dirname,'upgrades.html'));
 const names=await page.evaluate(()=>Object.keys(SPRITES));
 for(const name of names){
  await page.evaluate(async n=>{document.body.style.background='transparent';document.body.innerHTML=`<svg viewBox="0 0 300 300" width="256" height="256" style="display:block">${SPRITES[n]}</svg>`;await Promise.all([...document.querySelectorAll('image')].map(i=>i.decode()))},name);
  fs.writeFileSync(path.join(out,name+'.png'),await page.screenshot({omitBackground:true}));
 }
 console.log(names.length+' sprites en '+out);
 await browser.close();
})();
