// Exporta los sprites de los enemigos nuevos a la carpeta del juego: node export-enemies.js [carpeta]
// Necesita Playwright con Chromium. Abre sprites.html y también guarda su lámina, ../sprites.png.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const out=process.argv[2]||path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage({viewport:{width:256,height:256}});
 page.on('pageerror',e=>{console.error(e.message);process.exit(1)});
 await page.goto('file://'+path.join(__dirname,'sprites.html'));
 const names=await page.evaluate(()=>Object.keys(SPRITES));
 for(const name of names){
  await page.evaluate(n=>{document.body.style.background='transparent';document.body.innerHTML=SPRITES[n]},name);
  fs.writeFileSync(path.join(out,name+'.png'),await page.screenshot({omitBackground:true}));
 }
 await page.setViewportSize({width:1700,height:1300});
 await page.evaluate(()=>{document.body.innerHTML=sheetSprites()});
 await page.evaluate(()=>document.fonts.ready);
 await page.locator('body > div').screenshot({path:path.join(__dirname,'../sprites.png')});
 console.log(names.length+' sprites en '+out);
 await browser.close();
})();
