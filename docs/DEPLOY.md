# Public demo deploy (free tier)

**Architecture:** API on [Fly.io](https://fly.io) (HTTPS, SQLite + uploads on a volume, SignalR) · Web on [Vercel](https://vercel.com) (static Expo export).

## 1. Deploy the API (Fly.io)

Prerequisites: [Install flyctl](https://fly.io/docs/hands-on/install-flyctl/) and run `fly auth login`.

From the **repo root**:

```bash
# First time only — pick a unique app name when prompted (edit fly.toml app = ...)
fly launch --no-deploy

# Persistent disk (1 GB is enough for demos) — use same region as primary_region in fly.toml
fly volumes create nursery_data --size 1 --region cdg

# Strong JWT secret (required for production)
fly secrets set Jwt__Key="$(openssl rand -base64 32)"

fly deploy
```

Note the HTTPS URL, e.g. `https://little-stars-nursery-api.fly.dev`.

Verify: open `https://YOUR-APP.fly.dev/health` → `{"ok":true}`  
Swagger: `https://YOUR-APP.fly.dev/swagger`

**Cold start:** free machines sleep when idle; first request may take ~10–20s.

## 2. Deploy the web app (Vercel)

1. Push this repo to GitHub (already on `regbilal/NurseryAPP`).
2. [Import the project in Vercel](https://vercel.com/new).
3. Set **Root Directory** to `apps/mobile`.
4. **Environment variable** (Production + Preview):

   | Name | Value |
   |------|--------|
   | `EXPO_PUBLIC_API_URL` | `https://YOUR-APP.fly.dev` |

5. Deploy. Vercel runs `npm run build:web` and serves `dist/`.

6. **Project settings (important):**
   - **Root Directory:** either leave at repo root (uses root `vercel.json`) **or** set to `apps/mobile` (uses `apps/mobile/vercel.json`). Do not leave root unset if you only configured `apps/mobile` in the UI without setting Root Directory.
   - **Output Directory:** leave **empty** so `vercel.json` `outputDirectory` applies (`dist` or `apps/mobile/dist`). A custom value like `public` causes a **404**.
   - **Build Command:** leave **empty** unless you override on purpose.
   - Redeploy after env changes (Production + Preview).

Your public app URL will look like `https://nursery-app-xxx.vercel.app`.

### Vercel 404 troubleshooting

| Symptom | Fix |
|---------|-----|
| Vercel “404 NOT_FOUND” on `/` | Build did not produce `index.html` — check **Deployments → Build Logs** for `Exported: dist`. Clear **Output Directory** in project settings. |
| Repo root import (no Root Directory) | Push latest `main`; root `vercel.json` builds `apps/mobile` into `apps/mobile/dist`. |
| Root Directory = `apps/mobile` | Use `apps/mobile/vercel.json`; output must be `dist`. |
| App loads but API fails | Set `EXPO_PUBLIC_API_URL=https://YOUR-APP.fly.dev` and **redeploy** (Expo bakes this in at build time). |

## 3. Test

| Channel | How |
|---------|-----|
| **Browser** | Open the Vercel URL; demo logins on Login screen |
| **Phone (Expo Go)** | `cd apps/mobile && npx expo start` → scan QR → set **API URL** on login to `https://YOUR-APP.fly.dev` |

Demo accounts: see root [README.md](../README.md).

## Local production-like test

```bash
# Terminal 1 — API with Fly-like paths (optional)
set NURSERY_DATA_DIR=c:\temp\nursery-data
set ConnectionStrings__Default=Data Source=c:\temp\nursery-data\nursery.db
cd src/Nursery.Api
dotnet run

# Terminal 2 — web build
cd apps/mobile
set EXPO_PUBLIC_API_URL=http://localhost:5285
npm run build:web
npx serve dist
```

## Cost notes

- Fly.io: small free allowance; volume + machine may require a card.
- Vercel: hobby tier is free for personal projects.

## Not on Vercel

The .NET API cannot run on Vercel serverless; always host the API on Fly (or Render/Railway) and only the Expo **web** export on Vercel.