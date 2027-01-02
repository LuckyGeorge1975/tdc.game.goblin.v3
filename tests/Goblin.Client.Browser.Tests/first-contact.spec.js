import { expect, test } from '@playwright/test';
import { fileURLToPath } from 'node:url';
import { mount, serve } from './static-site.mjs';

const defaultSite = fileURLToPath(new URL('../../artifacts/browser-smoke/wwwroot', import.meta.url));
const movement = 'Bewegung';
const fire = 'Feuer';
const gev = 'Gleiterbewegung';
const attacker = /Leichtgleiter \(a-light-skimmer-1\)/;
const attackLine = 'Angriff auf b-combat-skimmer-1: NE – keine Wirkung';

test('First Contact in the published browser client', async ({ page }) => {
    const { server, url } = await serve(process.env.GOBLIN_BROWSER_SITE ?? defaultSite);
    try {
        const errors = [];
        page.on('pageerror', error => errors.push(error.message));
        const main = page.waitForResponse(response => response.url() === new URL('main.js', url).href);
        const wasm = page.waitForResponse(response => {
            const path = new URL(response.url()).pathname;
            return path.startsWith(mount + '_framework/') && path.endsWith('.wasm');
        });
        expect((await page.goto(url)).ok()).toBe(true);
        expect((await main).ok()).toBe(true);
        expect((await wasm).ok()).toBe(true);
        await expect(page.locator('#app canvas')).toBeVisible();

        const app = new CanvasApp(page);
        await test.step('Start on side A and open the protocol', async () => {
            await app.phase(1, 'A', movement);
            expect((await app.read()).unit).toBe('Eigene Einheit wählen.');
            await app.click((await app.read()).protocol);
            await expect.poll(async () => (await app.read()).log).not.toBeNull();
        });

        await test.step('Advance the light skimmer in rounds 1 and 2, passing on side B', async () => {
            let from = [2, 2];
            for (const [round, normal, extra] of [
                [1, [5, 0], [8, 0]],
                [2, [12, 0], [15, 0]],
            ]) {
                await app.move(from, normal);
                await app.end(movement);
                await app.phase(round, 'A', fire);
                await app.end(fire);
                await app.phase(round, 'A', gev);
                await app.move(normal, extra);
                await app.end(gev);
                await app.handover('B');
                for (const phase of [movement, fire, gev]) {
                    await app.phase(round, 'B', phase);
                    await app.end(phase);
                }
                await app.handover('A');
                await app.phase(round + 1, 'A', movement);
                from = extra;
            }
        });

        await test.step('Preview 1:2, then fire once and spend the remaining shot', async () => {
            await app.move([15, 0], [17, 2]);
            await app.end(movement);
            await app.phase(3, 'A', fire);
            await app.select([17, 2]);
            expect((await app.read()).unit).toContain('Schüsse übrig 1');
            await app.cell([17, 3]);
            await expect.poll(async () => (await app.read()).preview)
                .toBe('Schuss möglich. Angriff 1 gegen Verteidigung 2, Verhältnis 1:2');
            expect((await app.read()).unit).toContain('Schüsse übrig 1');
            expect(await app.attacks()).toEqual([]);

            await app.button('primary', 'Feuern');
            await expect.poll(() => app.attacks()).toEqual([attackLine]);
            await expect.poll(async () => (await app.read()).unit).toContain('Schüsse übrig 0');
            expect((await app.read()).primary.enabled).toBe(false);

            // A second click on the same enemy cannot offer another confirmation.
            await app.cell([17, 3]);
            await expect.poll(async () => (await app.read()).preview)
                .toBe('Die Waffe hat kein Feuerrecht mehr.');
            expect((await app.read()).primary.enabled).toBe(false);
            expect(await app.attacks()).toEqual([attackLine]);
            expect(errors).toEqual([]);
        });
    } finally {
        await new Promise((done, reject) => server.close(error => error ? reject(error) : done()));
    }
});

class CanvasApp {
    constructor(page) {
        this.page = page;
    }

    async observe(method, args = []) {
        return this.page.evaluate(async ({ method, args }) => {
            const runtime = globalThis.getDotnetRuntime?.(0);
            if (!runtime) return null;
            const exports = await runtime.getAssemblyExports('Goblin.Client.Browser.dll');
            const observer = exports.Goblin?.Client?.Browser?.BrowserSmokeObservation;
            const result = observer?.[method](...args);
            return result == null ? null : JSON.parse(result);
        }, { method, args });
    }

    read() {
        return this.observe('Read');
    }

    async click(point) {
        expect(point).not.toBeNull();
        const canvas = await this.page.locator('#app canvas').boundingBox();
        expect(canvas).not.toBeNull();
        expect(point.x).toBeGreaterThanOrEqual(0);
        expect(point.x).toBeLessThan(canvas.width);
        expect(point.y).toBeGreaterThanOrEqual(0);
        expect(point.y).toBeLessThan(canvas.height);
        await this.page.mouse.click(canvas.x + point.x, canvas.y + point.y);
    }

    async cell(position) {
        await this.click(await this.observe('Cell', position));
    }

    async select(position) {
        await this.cell(position);
        await expect.poll(async () => (await this.read()).unit).toMatch(attacker);
    }

    async button(name, label) {
        await expect.poll(async () => (await this.read())?.[name]).toMatchObject({ label, enabled: true });
        await this.click((await this.read())[name].point);
    }

    end(phase) {
        return this.button('end', `${phase} beenden`);
    }

    async phase(round, side, phase) {
        await expect.poll(async () => (await this.read())?.header).toContain(
            `Ansicht Seite ${side} · Am Zug: ${side} · ${phase} · Runde ${round}`);
        await expect.poll(async () => (await this.read()).end.enabled).toBe(true);
    }

    async handover(side) {
        await this.button('primary', `An Seite ${side} übergeben`);
        await expect.poll(async () => (await this.read()).unit).toBe('Eigene Einheit wählen.');
    }

    async move(from, to) {
        await this.select(from);
        await this.cell(to);
        await expect.poll(async () => (await this.read()).preview).toMatch(/^Weg:/);
        await this.button('primary', 'Bewegen');
        await expect.poll(async () => (await this.read()).preview)
            .toBe('Bewegung für diese Phase bereits verbraucht.');
        await this.button('cancel', 'Abbrechen');
        await expect.poll(async () => (await this.read()).unit).toBe('Eigene Einheit wählen.');
        await this.select(to);
    }

    async attacks() {
        const { log } = await this.read();
        expect(log).not.toBeNull();
        return log.split('\n').filter(line => line.startsWith('Angriff'));
    }
}
