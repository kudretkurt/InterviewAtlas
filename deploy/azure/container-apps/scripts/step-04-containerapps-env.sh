#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
ensure_containerapp_extension
require_var RESOURCE_GROUP
require_var LOCATION
require_var CONTAINERAPPS_ENV
require_var LOG_ANALYTICS_WORKSPACE

print_step "Create/update Log Analytics workspace"
az monitor log-analytics workspace create \
  --resource-group "$RESOURCE_GROUP" \
  --workspace-name "$LOG_ANALYTICS_WORKSPACE" \
  --location "$LOCATION" \
  --output table

LAW_CUSTOMER_ID="$(az monitor log-analytics workspace show --resource-group "$RESOURCE_GROUP" --workspace-name "$LOG_ANALYTICS_WORKSPACE" --query customerId -o tsv)"
LAW_SHARED_KEY="$(az monitor log-analytics workspace get-shared-keys --resource-group "$RESOURCE_GROUP" --workspace-name "$LOG_ANALYTICS_WORKSPACE" --query primarySharedKey -o tsv)"

print_step "Create/update Container Apps environment"
if az containerapp env show --name "$CONTAINERAPPS_ENV" --resource-group "$RESOURCE_GROUP" >/dev/null 2>&1; then
  echo "Container Apps environment already exists: $CONTAINERAPPS_ENV"
else
  az containerapp env create \
    --name "$CONTAINERAPPS_ENV" \
    --resource-group "$RESOURCE_GROUP" \
    --location "$LOCATION" \
    --logs-workspace-id "$LAW_CUSTOMER_ID" \
    --logs-workspace-key "$LAW_SHARED_KEY" \
    --output table
fi

upsert_output LOG_ANALYTICS_CUSTOMER_ID "$LAW_CUSTOMER_ID"
upsert_output CONTAINERAPPS_ENV "$CONTAINERAPPS_ENV"

show_outputs_path
print_step "Done"
echo "Continue with: step-05-build-and-push-images.sh"
