import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
import { extname, resolve, sep } from 'node:path';

export const mount = '/goblin/first-contact/';
const types = {
    '.html': 'text/html',
    '.js': 'text/javascript',
    '.json': 'application/json',
    '.wasm': 'application/wasm',
    '.css': 'text/css',
};

export async function serve(root) {
    const directory = resolve(root);
    await readFile(resolve(directory, 'index.html'));
    const server = createServer(async (request, response) => {
        try {
            const path = new URL(request.url, 'http://localhost').pathname;
            if (!path.startsWith(mount)) {
                response.writeHead(404).end();
                return;
            }
            const relative = decodeURIComponent(path.slice(mount.length));
            const file = resolve(directory, relative || 'index.html');
            if (!file.startsWith(directory + sep)) {
                response.writeHead(404).end();
                return;
            }
            const bytes = await readFile(file);
            response.writeHead(200, {
                'Content-Type': types[extname(file)] ?? 'application/octet-stream',
            }).end(bytes);
        } catch (error) {
            const status = ['ENOENT', 'EISDIR', 'ENOTDIR'].includes(error.code) ? 404 : 500;
            response.writeHead(status).end();
        }
    });
    await new Promise((ready, reject) => {
        server.once('error', reject);
        server.listen(0, '127.0.0.1', ready);
    });
    return { server, url: `http://127.0.0.1:${server.address().port}${mount}` };
}
