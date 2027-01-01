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
const assert = require('node:assert/strict');
const repeats = Number(process.env.PILOT_REPEATS ?? 1);
assert(Number.isSafeInteger(repeats) && repeats > 0, 'PILOT_REPEATS must be a positive integer');
const viewport = {width:1280, height:720};
const cx = viewport.width / 2, cy = viewport.height / 2;

// Runs in the page. A different input or an unchanged image cannot acknowledge the action.
function matchesDraw({before, expected}) {
  const d = window.draw;
  if (!d || !(d.frame > before.frame && d.seq > before.seq && d.kind === expected.kind)) return false;
  const near = (a,b) => Math.abs(a-b) < .001;
  switch (expected.kind) {
    case 'tap':
      return d.col === expected.col && d.row === expected.row &&
        (d.col !== before.col || d.row !== before.row) &&
        near(d.zoom,before.zoom) && near(d.panX,before.panX) && near(d.panY,before.panY);
    case 'wheel':
      return near(d.zoom,expected.zoom) && !near(d.zoom,before.zoom) &&
        near(d.panX,0) && near(d.panY,0) && d.col === before.col && d.row === before.row;
    case 'drag':
      return near(d.panY,expected.panY) && !near(d.panY,before.panY) &&
        near(d.panX,0) && near(d.zoom,before.zoom) && d.col === before.col && d.row === before.row;
    case 'hover':
      return near(d.zoom,before.zoom);
    default:
      return false;
  }
}

async function waitDraw(page,before,expected,timeout=4000) {
  const handle = await page.waitForFunction(matchesDraw,{before,expected},{timeout});
  await handle.dispose();
}

// Cold page only. A real redraw must occur and the very same wheel check must time out.
async function negativeControl(page) {
  const before = await page.evaluate(() => {
    window.blocked = false;
    window.addEventListener('wheel', e => {
      e.stopImmediatePropagation();
      e.preventDefault();
      window.blocked = true;
    }, {capture:true, passive:false});
    return window.draw;
  });
  await page.mouse.move(615,320);
  await page.mouse.wheel(0,-60);
  await page.waitForFunction(() => window.blocked);
  await waitDraw(page,before,{kind:'hover'});
  await assert.rejects(waitDraw(page,before,{kind:'wheel',zoom:1.25},300),{name:'TimeoutError'});
  assert.equal(await page.evaluate(() => window.draw.zoom),before.zoom);
}

async function measure(page,size) {
  await page.evaluate(() => {
    window.times = [];
    window.ai = [];
    let last;
    function tick() {
      const t = performance.now();
      if (last !== undefined) times.push(t-last);
      last = t;
      while (performance.now()-t < 4) {}
      ai.push(performance.now()-t);
      window.tickId = requestAnimationFrame(tick);
    }
    window.startFrame = window.draw.frame;
    window.tickId = requestAnimationFrame(tick);
  });

  const latency = [];
  async function action(expected,send) {
    const [before,t] = await page.evaluate(() => [window.draw,performance.now()]);
    await send();
    try {
      await waitDraw(page,before,expected);
    } catch (error) {
      console.error({size,before,expected,actual:await page.evaluate(() => window.draw)});
      throw error;
    }
    latency.push(await page.evaluate(t => performance.now()-t,t));
  }

  // Pointy odd-r centers, independent of the page's hit test.
  const r = Math.min(2*cx/(Math.sqrt(3)*(size+.5)),2*cy/(1.5*size+.5));
  function tap(col,row,zoom=1,panY=0) {
    const x = col < 0 ? 10 : cx + Math.sqrt(3)*r*zoom*(col+.5+.5*(row%2)-(size+.5)/2);
    const y = row < 0 ? 10 : cy + panY + r*zoom*(1+1.5*row-(1.5*size+.5)/2);
    return action({kind:'tap',col,row},() => page.touchscreen.tap(Math.round(x),Math.round(y)));
  }
  const end = size-1, mid = size/2;
  for (const row of [0,mid,end]) {
    for (const col of [0,1,mid,end-1,end]) await tap(col,row);
    await tap(-1,-1);
  }
  await page.mouse.move(cx,cy);
  await action({kind:'wheel',zoom:1.25},() => page.mouse.wheel(0,-60));
  for (const sign of [1,-1]) {
    await page.mouse.move(cx,cy);
    await action({kind:'drag',panY:sign*90},async () => {
      await page.mouse.down();
      await page.mouse.move(cx,cy+sign*220);
      await page.mouse.up();
    });
    await tap(mid,sign === 1 ? 0 : end,1.25,sign*90);
  }
  await page.mouse.move(cx,cy);
  await action({kind:'wheel',zoom:1},() => page.mouse.wheel(0,60));

  const [frames,slices,mapFrames] = await page.evaluate(() => {
    cancelAnimationFrame(window.tickId);
    return [times,ai,window.draw.frame-window.startFrame];
  });
  function p95(samples) {
    assert(samples.length > 0);
    return samples.sort((a,b) => a-b)[Math.ceil(samples.length*.95)-1];
  }
  return {frame:p95(frames),rafIntervals:frames.length,mapFrames,input:p95(latency),
    actions:latency.length,ai:p95(slices)};
}

async function mobile(page,size) {
  await page.setViewportSize({width:390,height:844});
  await page.reload();
  await page.waitForFunction(()=>window.ready>0 && !!window.draw);
  const r = 390/(Math.sqrt(3)*(size+.5));
  const top = (844-(1.5*size+.5)*r)/2;
  for(const [col,row] of [[0,0],[size-1,size-1]]){
    const before = await page.evaluate(()=>window.draw);
    await page.touchscreen.tap(Math.round(Math.sqrt(3)*r*(col+.5+.5*(row%2))),
      Math.round(top+r*(1+1.5*row)));
    await waitDraw(page,before,{kind:'tap',col,row});
  }
  const client = await page.context().newCDPSession(page);
  const touch = (type,points)=>client.send('Input.dispatchTouchEvent',{type,touchPoints:points});
  const pair = dx=>[{x:195-dx,y:422,id:1},{x:195+dx,y:422,id:2}];
  await touch('touchStart',pair(50));
  await touch('touchMove',pair(100));
  await page.waitForFunction(()=>window.draw.kind==='pinch' && window.draw.zoom>1.8,null,{timeout:4000});
  await touch('touchEnd',[]);
  await page.waitForFunction(()=>window.draw.kind==='pinchEnd',null,{timeout:4000});
  await touch('touchStart',[{x:195,y:422,id:1}]);
  await touch('touchMove',[{x:280,y:422,id:1}]);
  await touch('touchEnd',[]);
  await page.waitForFunction(()=>window.draw.kind==='drag' && window.draw.panX>0,null,{timeout:4000});
  const d=await page.evaluate(()=>window.draw);
  assert.deepEqual([d.col,d.row],[size-1,size-1]);
  await client.detach();
}

server.listen(0,'127.0.0.1',async () => {
  let browser;
  try {
    browser = await chromium.launch({args:['--enable-unsafe-swiftshader']});
    console.log(browser.version());
    for (let run=1; run<=repeats; run++) {
      for (const size of [20,50,100]) for (const mode of ['ava','skia']) {
        const page = await browser.newPage({viewport,hasTouch:true});
        page.on('pageerror',e => console.error(e.message.slice(0,400)));
        page.on('console',m => {if (m.type()==='error') console.error(m.text().slice(0,200))});
        page.on('response',r => {if (!r.ok()) console.error(r.status(),r.url())});
        await page.goto('http://127.0.0.1:'+server.address().port+'/probe/?mode='+mode+'&size='+size);
        const ready = () => window.ready>0 && !!window.draw;
        await page.waitForFunction(ready,null,{timeout:15000});
        const cold = await page.evaluate(() => [window.ready,performance.getEntriesByType('resource')
          .reduce((s,r) => s+r.encodedBodySize,performance.getEntriesByType('navigation')[0].encodedBodySize)]);
        await negativeControl(page);
        await page.reload();
        await page.waitForFunction(ready);
        const warm = await page.evaluate(() => window.ready);
        const stats = await measure(page,size);
        await mobile(page,size);
        console.log(JSON.stringify({run,size,mode,mobile:true,cold,warm,blockedWheelRejected:true,...stats}));
        await page.close();
      }
    }
  } catch (e) {console.error(e);process.exitCode=1}
  finally {await browser?.close();server.close()}
});
