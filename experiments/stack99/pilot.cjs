const {chromium}=require('playwright-core');
const fs=require('node:fs'),path=require('node:path'),http=require('node:http');
const root=path.resolve(process.argv[2]||'bin/Release/net10.0/publish/wwwroot');
const server=http.createServer((req,res)=>{
  const url=new URL(req.url,'http://localhost').pathname;
  const file=path.resolve(root,url.slice(7)||'index.html');
  if (!url.startsWith('/probe/') || !file.startsWith(root+path.sep) || !fs.existsSync(file)) return res.writeHead(404).end();
  const br=fs.existsSync(file+'.br');
  res.setHeader('Content-Type',({'.js':'text/javascript','.wasm':'application/wasm','.html':'text/html','.json':'application/json'})[path.extname(file)]||'application/octet-stream');
  if(br)res.setHeader('Content-Encoding','br');
  res.setHeader('Cache-Control','public,max-age=3600');
  fs.createReadStream(file+(br?'.br':'')).pipe(res);
});
server.listen(0,'127.0.0.1',async()=>{
  let browser;
  try {
    browser=await chromium.launch({args:['--enable-unsafe-swiftshader']});
    console.log(browser.version());
    for (const size of [20,50,100]) for (const mode of ['ava','skia']){
      const page=await browser.newPage({viewport:{width:1280,height:720},hasTouch:true});
      page.on('pageerror',e=>console.error(e.message.slice(0,400)));
      page.on('console',m=>{if(m.type()==='error')console.error(m.text().slice(0,200))});
      page.on('response',r=>{if(!r.ok())console.error(r.status(),r.url())});
      await page.goto('http://127.0.0.1:'+server.address().port+'/probe/?mode='+mode+'&size='+size);
      await page.waitForFunction(()=>window.ready>0,null,{timeout:15000});
      const cold=await page.evaluate(()=>[ready,performance.getEntriesByType('resource').reduce((s,r)=>s+r.encodedBodySize,performance.getEntriesByType('navigation')[0].encodedBodySize)]);
      await page.reload();
      await page.waitForFunction(()=>window.ready>0);
      const warm=await page.evaluate(()=>ready);
      await page.evaluate(()=>{
        window.times=[];window.ai=[];
        let last=performance.now();
        function tick(){
          let t=performance.now();times.push(t-last);last=t;
          while(performance.now()-t<4){}
          ai.push(performance.now()-t);requestAnimationFrame(tick);
        }
        requestAnimationFrame(tick);
      });
      const latency=[];
      for(let i=0;i<24;i++){
        const [old,t]=await page.evaluate(()=>[window.frame,performance.now()]);
        const x=430+(i*61)%400,y=120+(i*41)%440;
        if(i%6===0)await page.touchscreen.tap(x,y);
        else if(i%6===3)await page.mouse.wheel(0,i<12?-60:60);
        else await page.mouse.move(x,y);
        await page.waitForFunction(f=>window.frame>f,old,{timeout:4000});
        latency.push(await page.evaluate(t=>performance.now()-t,t));
      }
      const [frames,slices]=await page.evaluate(()=>[times,ai]);
      const p95=x=>x.sort((a,b)=>a-b)[Math.ceil(x.length*.95)-1];
      console.log(JSON.stringify({size,mode,cold,warm,frame:p95(frames),input:p95(latency),ai:p95(slices)}));
      await page.close();
    }
  } catch(e){console.error(e);process.exitCode=1}
  finally{await browser?.close();server.close()}
});
