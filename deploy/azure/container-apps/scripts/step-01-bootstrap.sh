#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var SUBSCRIPTION_ID
require_var LOCATION
require_var RESOURCE_GROUP

print_step "Set subscription"
az account set --subscription "$SUBSCRIPTION_ID"
ACTIVE_SUBSCRIPTION_ID="$(az account show --query id -o tsv)"
ACTIVE_TENANT_ID="$(az account show --query tenantId -o tsv)"

upsert_output SUBSCRIPTION_ID "$ACTIVE_SUBSCRIPTION_ID"
upsert_output TENANT_ID "$ACTIVE_TENANT_ID"

print_step "Register required resource providers"
az provider register --namespace Microsoft.App >/dev/null
az provider register --namespace Microsoft.ContainerRegistry >/dev/null
az provider register --namespace Microsoft.OperationalInsights >/dev/null
az provider register --namespace Microsoft.DBforPostgreSQL >/dev/null

print_step "Create resource group"
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --output table

print_step "Create/update budget (best effort)"
START_DATE="$(date -u +%Y-%m-01)"
END_DATE="$(( $(date -u +%Y) + 1 ))-12-31"

if [[ -n "${BUDGET_NAME:-}" && -n "${BUDGET_AMOUNT_USD:-}" ]]; then
  set +e
  az consumption budget create \
    --budget-name "$BUDGET_NAME" \
    --amount "$BUDGET_AMOUNT_USD" \
    --category Cost \
    --scope "/subscriptions/$ACTIVE_SUBSCRIPTION_ID" \
    --time-grain Monthly \
    --start-date "$START_DATE" \
    --end-date "$END_DATE" \
    --output none
  BUDGET_EXIT=$?
  set -e

  if [[ $BUDGET_EXIT -ne 0 ]]; then
    echo "Budget creation skipped (insufficient permissions or unsupported offer)."
  else
    echo "Budget created/updated: $BUDGET_NAME"
  fi
fi

show_outputs_path
print_step "Done"
echo "Bootstrap complete. Continue with: step-02-acr.sh"
