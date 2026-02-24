#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP
require_var LOCATION
require_var ACR_NAME

print_step "Create/update Azure Container Registry"
az acr create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$ACR_NAME" \
  --sku Basic \
  --admin-enabled true \
  --location "$LOCATION" \
  --output table

ACR_LOGIN_SERVER="$(az acr show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query loginServer -o tsv)"
ACR_USERNAME="$(az acr credential show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query username -o tsv)"
ACR_PASSWORD="$(az acr credential show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query 'passwords[0].value' -o tsv)"

upsert_output ACR_LOGIN_SERVER "$ACR_LOGIN_SERVER"
upsert_output ACR_USERNAME "$ACR_USERNAME"
upsert_output ACR_PASSWORD "$ACR_PASSWORD"

show_outputs_path
print_step "ACR details"
echo "ACR_LOGIN_SERVER=$ACR_LOGIN_SERVER"
echo "Continue with: step-03-postgres.sh"
