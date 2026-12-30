// Exporta los sprites de los jefes de la Calle a la carpeta del juego: node export-street.js [carpeta]
// Necesita Playwright con Chromium. Abre street-variants.html y también guarda su lámina, ../variantes-calle.png.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const out=process.argv[2]||path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage({viewport:{width:256,height:256}});
 page.on('pageerror',e=>{console.error(e.message);process.exit(1)});
 await page.goto('file://'+path.join(__dirname,'street-variants.html'));
 const names=await page.evaluate(()=>Object.keys(SPRITES));
 for(const name of names){
  await page.evaluate(n=>{document.body.style.background='transparent';document.body.innerHTML=SPRITES[n]},name);
  fs.writeFileSync(path.join(out,name+'.png'),await page.screenshot({omitBackground:true}));
 }
 await page.setViewportSize({width:1840,height:1200});
 await page.evaluate(()=>{document.body.innerHTML=sheetV()});
 await page.evaluate(()=>document.fonts.ready);
 await page.locator('body > div').screenshot({path:path.join(__dirname,'../variantes-calle.png')});
 console.log(names.length+' sprites en '+out);
 await browser.close();
})();
