# Azure Container Apps Deployment Kit

This folder contains step-by-step scripts for deploying InterviewAtlas to Azure with:
- Azure Container Apps (`api` + `web`)
- Azure Database for PostgreSQL Flexible Server
- Azure Container Registry (ACR)
- GitHub Actions CI/CD with OIDC

## 1) Prepare env file

```bash
cd /Users/kudretkurt/RiderProjects/InterviewAtlas/deploy/azure/container-apps
cp .env.example .env
```

Fill all required values in `.env`.

If Step 3 fails with a location restriction for PostgreSQL, set `POSTGRES_LOCATION` in `.env`
to a supported region (for example `northeurope`) and rerun Step 3.

## 2) Run steps in order

```bash
cd /Users/kudretkurt/RiderProjects/InterviewAtlas/deploy/azure/container-apps
bash scripts/step-00-prereqs.sh
bash scripts/step-01-bootstrap.sh
bash scripts/step-02-acr.sh
bash scripts/step-03-postgres.sh
bash scripts/step-04-containerapps-env.sh
bash scripts/step-05-build-and-push-images.sh
bash scripts/step-06-deploy-container-apps.sh
bash scripts/step-07-github-oidc.sh
bash scripts/step-08-smoke-test.sh
# optional: auto-set GitHub secrets/variables via gh CLI
bash scripts/step-09-configure-github.sh
```

## 3) Useful helper commands

```bash
bash scripts/status.sh
bash scripts/cleanup-delete-resource-group.sh
```

## Output variables

Scripts write discovered/generated values into:
- `.outputs.env`

Examples:
- `ACR_LOGIN_SERVER`
- `POSTGRES_CONNECTION_STRING`
- `API_IMAGE`, `WEB_IMAGE`
- `API_URL`, `WEB_URL`
- `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`

## GitHub CI/CD

Workflow file:
- `.github/workflows/deploy-azure-container-apps.yml`

Set these **GitHub Secrets**:
- `AZURE_CLIENT_ID`
- `AZURE_TENANT_ID`
- `AZURE_SUBSCRIPTION_ID`
- `POSTGRES_CONNECTION_STRING`
- `SEED_ADMIN_EMAIL`
- `SEED_ADMIN_PASSWORD`
- `SEED_MEMBER_EMAIL`
- `SEED_MEMBER_PASSWORD`

Set these **GitHub Variables**:
- `AZURE_RESOURCE_GROUP`
- `AZURE_CONTAINERAPPS_ENV`
- `AZURE_LOCATION`
- `AZURE_ACR_NAME`
- `AZURE_API_APP_NAME`
- `AZURE_WEB_APP_NAME`

## Notes

- For cost control, scripts deploy with `minReplicas=0` and small CPU/memory.
- Step 5 builds `linux/amd64` images (important for Apple Silicon hosts).
- If local Docker push to ACR times out, force cloud build:
  `USE_ACR_BUILD=1 bash scripts/step-05-build-and-push-images.sh`
- If ACR Tasks are blocked in your subscription, force local fallback:
  `FORCE_LOCAL_PUSH=1 bash scripts/step-05-build-and-push-images.sh`
- Keep this setup for dev/staging while using Azure credit.
- Do not commit `.env` or `.outputs.env`.
