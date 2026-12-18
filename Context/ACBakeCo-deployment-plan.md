# A&C Bake Co. Deployment Plan

Status: decided. Items marked **CHECK** must be confirmed before paying or relying on them.

## 1. Architecture

```
Customer's browser
      |
      |  1. loads the website
      v
Vercel or Netlify  (Angular frontend, static files)
      |
      |  2. HTTPS calls to the API
      v
Hostinger VPS, Singapore (KVM 1)
   |-- Caddy or NGINX    (HTTPS, forwards requests)
   |-- ASP.NET Core API  (Docker container)
   '-- PostgreSQL        (Docker container, not reachable from the internet)
```

| Part | Where | Why |
|---|---|---|
| Angular frontend | Vercel or Netlify | Free, fast, built for static sites |
| ASP.NET Core API | Hostinger VPS | Always on, no sleep, no cold start |
| PostgreSQL | Same Hostinger VPS | Always on. API and database are on one machine, so queries are fast. |

Why not Render and Neon: the free plans sleep after 15 minutes (Render) and 5 minutes (Neon), which made the earlier projects slow. Azure was not possible because it needs a card for identity verification.

## 2. Hostinger VPS

**Plan:** KVM 1 (1 vCPU, 4 GB RAM, 50 GB NVMe, 4 TB bandwidth). Move up to KVM 2 only if the bakery's traffic outgrows it.

**Price (from Hostinger's Philippines page, saved copy):** about ₱409 a month with a 24-month term, which is ₱9,816 paid upfront. It renews at about ₱679 a month. Shorter terms probably cost more per month. **CHECK** the checkout page.

### Check before paying
1. **Payment methods.** Does checkout offer GCash or Maya? Hostinger's own pages list only cards, while one third-party review says GCash, Maya, and PayPal are accepted.
2. **Server location.** Can you choose Singapore?
3. **Billing term and refund.** What does a shorter term cost? Read the 30-day money-back policy.
4. **Recent reviews** of Hostinger VPS performance and support.

## 3. Domain and HTTPS

- The frontend (on Vercel or Netlify) calls the API from the browser, so the API **must use HTTPS**. Browsers block a secure page from calling a plain HTTP API.
- HTTPS needs a **domain name** pointing to the VPS (for example `api.yourdomain.com`). **CHECK** the domain price and where to buy it.
- Use Caddy (gets HTTPS certificates automatically) or NGINX with Let's Encrypt.
- **CORS:** the API must allow the frontend's address, and only that address. Set it in `Program.cs` and read the allowed address from configuration.

## 4. Frontend Hosting: Vercel or Netlify

- Both can serve an Angular build.
- **CHECK the terms.** As far as I know, Vercel's free plan is for personal, non-commercial use, and A&C Bake Co. is a real business. Read both providers' current terms and pick the one that allows it.
- The Angular app needs the API address as an environment setting (production points to the API's domain).
- Angular routing needs a redirect rule so refreshing on a page like `/orders` returns `index.html` instead of a 404.

## 5. Server Setup Steps

1. Create the VPS (Ubuntu, Singapore). Use a plain Ubuntu image, not a preconfigured one, so Docker is under your control.
2. Create a non-root user, turn on SSH key login, and disable password login.
3. Turn on the firewall and open only ports 22 (SSH), 80, and 443.
4. Install Docker and Docker Compose.
5. Point the domain at the VPS.
6. Write `docker-compose.yml` with three services: `api`, `db` (PostgreSQL), and `caddy`.
7. Keep secrets (database password, JWT key) in an `.env` file on the server. Never commit it.
8. Start everything and run the migrations (see section 7).
9. Deploy the frontend and set its API address.
10. Test a full order, from cart to admin confirmation.

### `docker-compose.yml` rules
- Add `restart: unless-stopped` to every service, so they start again after a reboot.
- Do **not** publish PostgreSQL's port. Only the API container can reach it.
- Put the database data in a named volume, so data survives container updates.

## 6. Backups (required)

One server means one copy of the data.

- Run `pg_dump` on a schedule (daily is a good start) from a cron job.
- Copy the dump files to a **different place**, not only the same server. Choose where. **CHECK** options (another free cloud drive, or a second small storage service).
- **Test a restore** at least once before launch. A backup that has never been restored is not proven.

## 7. Migrations in Production

- Apply EF Core migrations in a controlled step, for example a one-off command or a separate container that runs before the API starts.
- Do not apply them automatically on every app start without thinking about it.
- Take a backup before each migration that changes tables.

## 8. Security

- PostgreSQL is not reachable from the internet.
- Firewall on. SSH keys only.
- HTTPS only. Redirect HTTP to HTTPS.
- Secrets in environment variables, never in git.
- CORS limited to the real frontend address.
- Keep Ubuntu and Docker images updated.
- Admin accounts use strong passwords. Seed them on the server, not through a public page.

## 9. CI/CD (after the app works)

- GitHub Actions on every push: build and run tests.
- On the main branch: build the Docker image and deploy it to the VPS (SSH step or a container registry plus a pull on the server).
- Show the build status badge in the README.
- Vercel or Netlify deploys the frontend from GitHub on its own.

## 10. Timeline

| When | Step |
|---|---|
| First 1 to 2 weeks | Buy the VPS (after the checks in section 2). Deploy the **empty skeleton** API and a placeholder frontend, to find problems early. |
| During development | Develop locally with PostgreSQL in Docker. Redeploy often. |
| After the order workflow works | Add GitHub Actions and automatic deploys. |
| Before the owners try it | Set up backups and test a restore. |
| January 27 to 31 | Final deploy, test with April and Christopher. |

## 11. Costs

| Item | Cost |
|---|---|
| Hostinger KVM 1 | About ₱409 a month on the 24-month promo, ₱9,816 upfront. About ₱679 a month after renewal. |
| Domain | **CHECK** |
| Vercel or Netlify | Free, if the terms allow business use |
| Backup storage | **CHECK** |

## 12. Open Questions

1. Does Hostinger checkout accept GCash or Maya, and can you pick Singapore?
2. Is a shorter billing term affordable, so you are not locked in for 24 months?
3. Which domain name, and where will you buy it?
4. Where will the backup files be stored?
5. Vercel or Netlify: whose terms allow a small business site?
