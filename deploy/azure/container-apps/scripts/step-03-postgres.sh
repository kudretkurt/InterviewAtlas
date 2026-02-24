#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP
require_var LOCATION
require_var POSTGRES_SERVER
require_var POSTGRES_DB
require_var POSTGRES_ADMIN_USER
require_var POSTGRES_ADMIN_PASSWORD
require_var POSTGRES_SKU
require_var POSTGRES_TIER
require_var POSTGRES_VERSION

PG_LOCATION="${POSTGRES_LOCATION:-$LOCATION}"

print_step "Create/update PostgreSQL Flexible Server"
if az postgres flexible-server show --resource-group "$RESOURCE_GROUP" --name "$POSTGRES_SERVER" >/dev/null 2>&1; then
  echo "PostgreSQL server already exists: $POSTGRES_SERVER"
else
  az postgres flexible-server create \
    --resource-group "$RESOURCE_GROUP" \
    --name "$POSTGRES_SERVER" \
    --location "$PG_LOCATION" \
    --admin-user "$POSTGRES_ADMIN_USER" \
    --admin-password "$POSTGRES_ADMIN_PASSWORD" \
    --sku-name "$POSTGRES_SKU" \
    --tier "$POSTGRES_TIER" \
    --version "$POSTGRES_VERSION" \
    --storage-size 32 \
    --yes \
    --output none
fi

print_step "Create database if missing"
az postgres flexible-server db create \
  --resource-group "$RESOURCE_GROUP" \
  --server-name "$POSTGRES_SERVER" \
  --database-name "$POSTGRES_DB" \
  --output none

print_step "Allow Azure services firewall rule"
# Azure CLI syntax varies by version:
# - Newer: --name <server> --rule-name <rule>
# - Older: --server-name <server> --name <rule>
if az postgres flexible-server firewall-rule create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$POSTGRES_SERVER" \
  --rule-name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0 \
  --output none >/dev/null 2>&1; then
  echo "Firewall rule configured with current CLI syntax."
else
  az postgres flexible-server firewall-rule create \
    --resource-group "$RESOURCE_GROUP" \
    --server-name "$POSTGRES_SERVER" \
    --name AllowAzureServices \
    --start-ip-address 0.0.0.0 \
    --end-ip-address 0.0.0.0 \
    --output none
fi

POSTGRES_HOST="$(az postgres flexible-server show --resource-group "$RESOURCE_GROUP" --name "$POSTGRES_SERVER" --query fullyQualifiedDomainName -o tsv)"
POSTGRES_CONNECTION_STRING="Host=${POSTGRES_HOST};Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_ADMIN_USER};Password=${POSTGRES_ADMIN_PASSWORD};Ssl Mode=Require;Trust Server Certificate=true"

upsert_output POSTGRES_HOST "$POSTGRES_HOST"
upsert_output POSTGRES_CONNECTION_STRING "$POSTGRES_CONNECTION_STRING"
upsert_output POSTGRES_LOCATION "$PG_LOCATION"

show_outputs_path
print_step "PostgreSQL details"
echo "POSTGRES_HOST=$POSTGRES_HOST"
echo "POSTGRES_LOCATION=$PG_LOCATION"
echo "Continue with: step-04-containerapps-env.sh"
