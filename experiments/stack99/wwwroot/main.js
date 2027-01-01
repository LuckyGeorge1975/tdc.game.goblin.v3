import {dotnet} from './_framework/dotnet.js';
const runtime=await dotnet.create();
const params=new URLSearchParams(location.search);
await runtime.runMain(runtime.getConfig().mainAssemblyName,[params.get('size')||'20',params.get('mode')||'ava']);
