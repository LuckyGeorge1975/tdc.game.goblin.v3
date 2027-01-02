import { defineConfig } from '@playwright/test';

export default defineConfig({
    testDir: '.',
    timeout: 90_000,
    expect: { timeout: 10_000 },
    use: {
        browserName: 'chromium',
        viewport: { width: 1280, height: 900 },
        deviceScaleFactor: 1,
        launchOptions: { executablePath: process.env.GOBLIN_CHROMIUM },
        trace: 'retain-on-failure',
    },
});
