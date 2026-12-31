// Enseña el movimiento de los dibujos sin abrir Unity, con las mallas que calcula el código del juego.
//   dotnet run --project Tools/CoreTests -- --motion /tmp/poses.json
//   node Design/Animaciones/Fuentes/preview.js /tmp/poses.json carpeta columnas tamaño nombre[:asleep|:distracted|:still][=sprite[+párpados]] ...
// Guarda un PNG por fotograma, a 30 por segundo. Necesita Playwright con Chromium.
const path=require('path'),fs=require('fs'),{chromium}=require('playwright');
const [poses,out,cols,size,...names]=process.argv.slice(2),data=JSON.parse(fs.readFileSync(poses));
const sprites=path.join(__dirname,'../../../Assets/KingOfTheStreet/Resources/Sprites');
(async()=>{
 const browser=await chromium.launch(),page=await browser.newPage();
 page.on('pageerror',e=>{console.error(e.message);process.exit(1)});
 await page.goto('file://'+path.join(__dirname,'preview.html'));
 const list=names.map(n=>{const [pose,sprite]=n.split('='),[name,lids]=(sprite||pose.split(':')[0]).split('+');return {name,lids,poses:data.poses[pose],still:/:(asleep|distracted)$/.test(pose)}});
 await page.evaluate(a=>setup(...a),[data.side,+cols,+size,list.length]);
 for(const name of new Set(list.flatMap(i=>i.lids?[i.name,i.lids]:[i.name])))await page.evaluate(a=>load(...a),[name,'data:image/png;base64,'+fs.readFileSync(path.join(sprites,name+'.png')).toString('base64')]);
 fs.mkdirSync(out,{recursive:true});
 const step=+(process.env.STEP||1);
 for(let f=0;f<data.frames;f+=step){
  const url=await page.evaluate(l=>{frame(l);return c.toDataURL()},list.map(i=>[i.lids&&(i.still||data.closed[f])?[i.name,i.lids]:[i.name],i.poses[f]]));
  fs.writeFileSync(path.join(out,String(f).padStart(3,'0')+'.png'),Buffer.from(url.split(',')[1],'base64'));
 }
 await browser.close();
})();
