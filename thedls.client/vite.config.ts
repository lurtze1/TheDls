import { fileURLToPath, URL } from 'node:url';

import { defineConfig, loadEnv, type ServerOptions } from 'vite';
import plugin from '@vitejs/plugin-vue';
import fs from 'fs';
import path from 'path';
import { env } from 'process';

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
    const envVars = loadEnv(mode, process.cwd(), '');

    // Determine API target - use env var in Docker, default to local dev server
    const apiTarget = envVars.VITE_API_URL || 'https://localhost:5001';

    // Check if running in Docker (no HTTPS certs needed)
    const isDocker = envVars.VITE_DOCKER === 'true';

    // HTTPS configuration for local development
    let httpsConfig: ServerOptions['https'] = undefined;
    if (!isDocker) {
        const baseFolder =
            env.APPDATA !== undefined && env.APPDATA !== ''
                ? `${env.APPDATA}/ASP.NET/https`
                : `${env.HOME}/.aspnet/https`;

        const certificateName = "thedls.client";
        const certFilePath = path.join(baseFolder, `${certificateName}.pem`);
        const keyFilePath = path.join(baseFolder, `${certificateName}.key`);

        if (!fs.existsSync(baseFolder)) {
            fs.mkdirSync(baseFolder, { recursive: true });
        }

        if (fs.existsSync(certFilePath) && fs.existsSync(keyFilePath)) {
            httpsConfig = {
                key: fs.readFileSync(keyFilePath),
                cert: fs.readFileSync(certFilePath),
            };
        }
    }

    return {
        plugins: [plugin()],
        resolve: {
            alias: {
                '@': fileURLToPath(new URL('./src', import.meta.url))
            }
        },
        server: {
            host: true,
            port: 5173,
            https: httpsConfig,
            proxy: {
                '/api': {
                    target: apiTarget,
                    changeOrigin: true,
                    secure: false
                }
            }
        }
    };
});
