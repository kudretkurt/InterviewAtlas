# Azure Deployment Guide

This document covers a legacy Azure Container Instances (ACI) approach.

For the current Azure Container Apps deployment flow (recommended), use:

- `deploy/azure/container-apps/README.md`
- `deploy/azure/container-apps/scripts/step-01-bootstrap.sh` ... `step-08-smoke-test.sh`
- `.github/workflows/deploy-azure-container-apps.yml`

## Architecture Overview

```
GitHub Repository
    ↓ (push to main)
    ↓
GitHub Actions Workflow
    ↓ (build & push images)
    ↓
Azure Container Registry (ACR)
    ↓ (deploy)
    ├─→ Azure Container Instances (ACI) - API
    └─→ Azure Container Instances (ACI) - Web UI
    
Azure Database for PostgreSQL (Flexible Server)
    ↑
    └─ Connected via environment variables
```

## Prerequisites

- Azure subscription with Owner or Contributor role
- Azure CLI installed (`az --version`)
- GitHub repository with admin access
- Docker images pushed to ACR (automated by GitHub Actions)

## Setup Steps

### 1. Register Azure Resource Providers

Before creating resources, register required providers:

```powershell
az provider register --namespace Microsoft.ContainerRegistry
az provider register --namespace Microsoft.DBforPostgreSQL
az provider register --namespace Microsoft.ContainerInstances
```

Wait for registration to complete:

```powershell
while ((az provider show --namespace Microsoft.ContainerRegistry --query "registrationState" -o tsv) -ne "Registered") {
  Start-Sleep -Seconds 5
  Write-Output "Waiting for providers..."
}
```

### 2. Create Resource Group

```powershell
$env:RG = 'InterviewAtlas'
$env:LOCATION = 'westeurope'

az group create --name $env:RG --location $env:LOCATION
```

### 3. Create Azure Container Registry (ACR)

```powershell
$env:ACR_NAME = "atlasacr$(Get-Random -Minimum 1000 -Maximum 9999)"

az acr create `
  --resource-group $env:RG `
  --name $env:ACR_NAME `
  --sku Basic `
  --location $env:LOCATION
```

Retrieve credentials:

```powershell
$acrCreds = az acr credential show -n $env:ACR_NAME -g $env:RG -o json | ConvertFrom-Json
Write-Output "Login Server: $($acrCreds.loginServer)"
Write-Output "Username: $($acrCreds.username)"
Write-Output "Password: $($acrCreds.passwords[0].value)"
```

### 4. Create Azure Database for PostgreSQL

```powershell
$env:POSTGRES_NAME = 'ia-postgres'
$env:POSTGRES_ADMIN = 'postgres'
$env:POSTGRES_PW = 'YourSecurePassword123!'

az postgres flexible-server create `
  --resource-group $env:RG `
  --name $env:POSTGRES_NAME `
  --location $env:LOCATION `
  --admin-user $env:POSTGRES_ADMIN `
  --admin-password $env:POSTGRES_PW `
  --tier Burstable `
  --sku-name Standard_B1ms `
  --version 16
```

Allow Azure services to connect (required for ACI):

```powershell
az postgres flexible-server firewall-rule create `
  --resource-group $env:RG `
  --server-name $env:POSTGRES_NAME `
  --name AllowAllAzureIps `
  --start-ip-address 0.0.0.0 `
  --end-ip-address 0.0.0.0
```

Get the connection string:

```powershell
$pgHost = az postgres flexible-server show -g $env:RG -n $env:POSTGRES_NAME --query fullyQualifiedDomainName -o tsv
$pgConn = "postgresql://$($env:POSTGRES_ADMIN):$($env:POSTGRES_PW)@$pgHost:5432/InterviewAtlas"
Write-Output "Connection String: $pgConn"
```

### 5. Create Azure Service Principal (for GitHub Actions)

```powershell
$subId = az account show --query id -o tsv

$spJson = az ad sp create-for-rbac `
  --name "GitHub-InterviewAtlas" `
  --role contributor `
  --scopes "/subscriptions/$subId/resourceGroups/$env:RG" `
  --sdk-auth

Write-Output $spJson
```

**Important**: Save the entire JSON output — you'll need it for the `AZURE_CREDENTIALS` secret.

### 6. Add GitHub Secrets

In your GitHub repository, go to **Settings → Secrets and variables → Actions** and add these secrets:

| Secret Name | Value |
|---|---|
| `AZURE_CREDENTIALS` | Full JSON output from step 5 |
| `ACR_LOGIN_SERVER` | `<acrLoginServer>` from step 3 |
| `ACR_USERNAME` | `<username>` from step 3 |
| `ACR_PASSWORD` | `<password>` from step 3 |
| `POSTGRESQL_CONNECTION_STRING` | Connection string from step 4 |

### 7. Deploy via GitHub Actions

Push your code to the `main` branch:

```powershell
git add .
git commit -m "Deploy to Azure"
git push origin main
```

GitHub Actions will:
1. Build Docker images for API and Web
2. Push them to ACR
3. Deploy containers to ACI
4. Display public URLs

Check workflow status in GitHub **Actions** tab.

## Accessing Your Deployment

After the workflow completes, retrieve container URLs:

```powershell
# Get API container FQDN
az container show -g $env:RG -n ia-api --query ipAddress.fqdn -o tsv

# Get Web container FQDN
az container show -g $env:RG -n ia-web --query ipAddress.fqdn -o tsv
```

URLs will be like:
- **API Swagger**: `http://<api-fqdn>:8080/swagger`
- **Web UI**: `http://<web-fqdn>:8080`

**Default Credentials** (seeded during deployment):
- Email: `admin@local`
- Password: `Admin123$`

## Monitoring & Troubleshooting

### View Container Logs

```powershell
az container logs -g $env:RG -n ia-api
az container logs -g $env:RG -n ia-web
```

### Check Container Status

```powershell
az container show -g $env:RG -n ia-api -o table
az container show -g $env:RG -n ia-web -o table
```

### Common Issues

**Container won't start:**
- Check logs: `az container logs -g InterviewAtlas -n ia-api`
- Verify postgres connection string in `POSTGRESQL_CONNECTION_STRING` secret
- Ensure firewall rule allows Azure services

**Workflow fails at build step:**
- Check GitHub Actions logs in the **Actions** tab
- Verify `ACR_LOGIN_SERVER`, `ACR_USERNAME`, `ACR_PASSWORD` secrets are correct

**Database connection fails:**
- Verify PostgreSQL server is running: `az postgres flexible-server show -g $env:RG -n ia-postgres`
- Check firewall rule includes `0.0.0.0` for Azure services
- Confirm connection string format: `postgresql://user:password@host:5432/dbname`

**Containers are slow or timing out:**
- Increase CPU/memory in GitHub Actions workflow (edit `.github/workflows/docker-deploy.yml`)
- Scale up PostgreSQL SKU from `Standard_B1ms` if needed

## Cost Estimation (westeurope, 2026)

Rough monthly costs (always-on):
- **Azure Container Registry (Basic)**: ~$10 USD
- **Azure Container Instances** (1 vCPU, 1 GB RAM × 2): ~$50-60 USD
- **Azure Database for PostgreSQL (Burstable B1ms)**: ~$30-40 USD
- **Disk/Storage**: ~$5-10 USD

**Total**: ~$95-120 USD/month for small staging/dev deployment.

For production, consider:
- Upgrading to **App Service** (~$15-50/month per plan)
- Switching to **AKS** for scale and cost optimization
- Using **vNet + Private Endpoints** to reduce data transfer costs

## Updating Deployment

To update your deployed application:

1. Make code changes and commit to `main`
2. Push to GitHub
3. GitHub Actions automatically rebuilds, pushes to ACR, and redeploys containers

Workflow triggers on every push to `main`. Edit `.github/workflows/docker-deploy.yml` to change this behavior (e.g., require approval, trigger on tags only).

## Production Considerations

This setup is suitable for **dev/staging**. For **production**, add:

- **High Availability**: Use App Service or AKS with auto-scaling
- **Secrets Management**: Move credentials to Azure Key Vault
- **Networking**: Deploy in VNet with Private Endpoints
- **TLS/SSL**: Enable HTTPS with App Service or Application Gateway
- **Monitoring**: Enable Application Insights and Azure Monitor
- **Backups**: Configure PostgreSQL backups and geo-restore
- **Immutable Images**: Use git commit SHA or semantic versioning for image tags (not `latest`)
- **Blue/Green Deployments**: Implement canary or blue/green strategy in workflow
- **Database Migrations**: Add pre-deployment job to run migrations safely

See `AZURE_DEPLOYMENT_PRODUCTION.md` for advanced setup.

## Quick Reference Commands

```powershell
# List all resources
az resource list -g InterviewAtlas -o table

# Stop containers (save costs during testing)
az container stop -g InterviewAtlas -n ia-api
az container stop -g InterviewAtlas -n ia-web

# Restart containers
az container start -g InterviewAtlas -n ia-api
az container start -g InterviewAtlas -n ia-web

# Delete entire resource group (WARNING: deletes everything)
az group delete -n InterviewAtlas --yes
```

## Support & Resources

- [Azure Container Instances Documentation](https://learn.microsoft.com/en-us/azure/container-instances/)
- [Azure Database for PostgreSQL Flexible Server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/)
- [Azure Container Registry](https://learn.microsoft.com/en-us/azure/container-registry/)
- [GitHub Actions for Azure](https://github.com/marketplace?query=azure)
