// Enseña el movimiento de los dibujos sin abrir Unity, con las mallas que calcula el código del juego.
//   dotnet run --project Tools/CoreTests -- --motion /tmp/poses.json
//   node Design/Animaciones/Fuentes/preview.js /tmp/poses.json carpeta columnas tamaño nombre[:asleep|:still][=sprite] ...
// Guarda un PNG por fotograma, a 30 por segundo. Necesita Playwright con Chromium.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const [poses,out,cols,size,...names]=process.argv.slice(2),data=JSON.parse(fs.readFileSync(poses));
const sprites=path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage();
 page.on('pageerror',e=>{console.error(e.message);process.exit(1)});
 await page.goto('file://'+path.join(__dirname,'preview.html'));
 const list=names.map(n=>{const [pose,sprite]=n.split('=');return [sprite||pose.split(':')[0],data.poses[pose]]});
 await page.evaluate(a=>setup(...a),[data.side,+cols,+size,list.length]);
 for(const [name] of list)await page.evaluate(a=>load(...a),[name,'data:image/png;base64,'+fs.readFileSync(path.join(sprites,name+'.png')).toString('base64')]);
 fs.mkdirSync(out,{recursive:true});
 const step=+(process.env.STEP||1);
 for(let f=0;f<data.frames;f+=step){
  const url=await page.evaluate(l=>{frame(l);return c.toDataURL()},list.map(([n,p])=>[n,p[f]]));
  fs.writeFileSync(path.join(out,String(f).padStart(3,'0')+'.png'),Buffer.from(url.split(',')[1],'base64'));
 }
 await browser.close();
})();
