#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
ensure_containerapp_extension
require_var RESOURCE_GROUP
require_var CONTAINERAPPS_ENV
require_var ACR_LOGIN_SERVER
require_var ACR_USERNAME
require_var ACR_PASSWORD
require_var POSTGRES_CONNECTION_STRING
require_var API_APP_NAME
require_var WEB_APP_NAME
require_var API_TARGET_PORT
require_var WEB_TARGET_PORT
require_var API_IMAGE
require_var WEB_IMAGE
require_var SEED_ADMIN_EMAIL
require_var SEED_ADMIN_PASSWORD
require_var SEED_MEMBER_EMAIL
require_var SEED_MEMBER_PASSWORD

wait_until_deleted() {
  local app_name="$1"
  local i
  for i in {1..24}; do
    if ! az containerapp show --name "$app_name" --resource-group "$RESOURCE_GROUP" >/dev/null 2>&1; then
      return 0
    fi
    sleep 5
  done
  return 1
}

reset_failed_app_if_needed() {
  local app_name="$1"
  if ! az containerapp show --name "$app_name" --resource-group "$RESOURCE_GROUP" >/dev/null 2>&1; then
    return 0
  fi

  local state
  state="$(az containerapp show --name "$app_name" --resource-group "$RESOURCE_GROUP" --query "properties.provisioningState" -o tsv 2>/dev/null || true)"
  if [[ "$state" == "Failed" ]]; then
    echo "Container app '$app_name' is in Failed provisioning state. Recreating..."
    az containerapp delete --name "$app_name" --resource-group "$RESOURCE_GROUP" --yes --output none
    wait_until_deleted "$app_name"
  fi
}

print_step "Deploy API Container App"
reset_failed_app_if_needed "$API_APP_NAME"
if az containerapp show --name "$API_APP_NAME" --resource-group "$RESOURCE_GROUP" >/dev/null 2>&1; then
  az containerapp registry set \
    --name "$API_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --server "$ACR_LOGIN_SERVER" \
    --username "$ACR_USERNAME" \
    --password "$ACR_PASSWORD" \
    --output none

  az containerapp update \
    --name "$API_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --image "$API_IMAGE" \
    --set-env-vars \
      "ASPNETCORE_ENVIRONMENT=Development" \
      "ASPNETCORE_URLS=http://+:8080" \
      "ConnectionStrings__Default=$POSTGRES_CONNECTION_STRING" \
      "Seed__AdminEmail=$SEED_ADMIN_EMAIL" \
      "Seed__AdminPassword=$SEED_ADMIN_PASSWORD" \
      "Seed__MemberEmail=$SEED_MEMBER_EMAIL" \
      "Seed__MemberPassword=$SEED_MEMBER_PASSWORD" \
    --min-replicas 0 \
    --max-replicas 1 \
    --output table
else
  az containerapp create \
    --name "$API_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --environment "$CONTAINERAPPS_ENV" \
    --image "$API_IMAGE" \
    --registry-server "$ACR_LOGIN_SERVER" \
    --registry-username "$ACR_USERNAME" \
    --registry-password "$ACR_PASSWORD" \
    --ingress external \
    --target-port "$API_TARGET_PORT" \
    --cpu 0.25 \
    --memory 0.5Gi \
    --min-replicas 0 \
    --max-replicas 1 \
    --env-vars \
      "ASPNETCORE_ENVIRONMENT=Development" \
      "ASPNETCORE_URLS=http://+:8080" \
      "ConnectionStrings__Default=$POSTGRES_CONNECTION_STRING" \
      "Seed__AdminEmail=$SEED_ADMIN_EMAIL" \
      "Seed__AdminPassword=$SEED_ADMIN_PASSWORD" \
      "Seed__MemberEmail=$SEED_MEMBER_EMAIL" \
      "Seed__MemberPassword=$SEED_MEMBER_PASSWORD" \
    --output table
fi

API_FQDN="$(az containerapp show --name "$API_APP_NAME" --resource-group "$RESOURCE_GROUP" --query properties.configuration.ingress.fqdn -o tsv)"
API_URL="https://${API_FQDN}"

print_step "Deploy Web Container App"
reset_failed_app_if_needed "$WEB_APP_NAME"
if az containerapp show --name "$WEB_APP_NAME" --resource-group "$RESOURCE_GROUP" >/dev/null 2>&1; then
  az containerapp registry set \
    --name "$WEB_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --server "$ACR_LOGIN_SERVER" \
    --username "$ACR_USERNAME" \
    --password "$ACR_PASSWORD" \
    --output none

  az containerapp update \
    --name "$WEB_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --image "$WEB_IMAGE" \
    --set-env-vars \
      "ASPNETCORE_ENVIRONMENT=Development" \
      "ASPNETCORE_URLS=http://+:8080" \
      "Api__BaseUrl=$API_URL" \
    --min-replicas 0 \
    --max-replicas 1 \
    --output table
else
  az containerapp create \
    --name "$WEB_APP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --environment "$CONTAINERAPPS_ENV" \
    --image "$WEB_IMAGE" \
    --registry-server "$ACR_LOGIN_SERVER" \
    --registry-username "$ACR_USERNAME" \
    --registry-password "$ACR_PASSWORD" \
    --ingress external \
    --target-port "$WEB_TARGET_PORT" \
    --cpu 0.25 \
    --memory 0.5Gi \
    --min-replicas 0 \
    --max-replicas 1 \
    --env-vars \
      "ASPNETCORE_ENVIRONMENT=Development" \
      "ASPNETCORE_URLS=http://+:8080" \
      "Api__BaseUrl=$API_URL" \
    --output table
fi

WEB_FQDN="$(az containerapp show --name "$WEB_APP_NAME" --resource-group "$RESOURCE_GROUP" --query properties.configuration.ingress.fqdn -o tsv)"
WEB_URL="https://${WEB_FQDN}"

upsert_output API_URL "$API_URL"
upsert_output WEB_URL "$WEB_URL"

show_outputs_path
print_step "Deployment URLs"
echo "API_URL=$API_URL"
echo "WEB_URL=$WEB_URL"
echo "Continue with: step-07-github-oidc.sh"
