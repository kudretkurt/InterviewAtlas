#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP
require_var SUBSCRIPTION_ID
require_var GITHUB_ORG
require_var GITHUB_REPO
require_var GITHUB_BRANCH
require_var AZURE_APP_REGISTRATION_NAME

print_step "Create or reuse Entra app registration"
APP_ID="$(az ad app list --display-name "$AZURE_APP_REGISTRATION_NAME" --query '[0].appId' -o tsv)"
if [[ -z "$APP_ID" ]]; then
  APP_ID="$(az ad app create --display-name "$AZURE_APP_REGISTRATION_NAME" --query appId -o tsv)"
  echo "Created app registration: $AZURE_APP_REGISTRATION_NAME"
else
  echo "Using existing app registration: $AZURE_APP_REGISTRATION_NAME"
fi

print_step "Create service principal (if missing)"
az ad sp create --id "$APP_ID" --output none 2>/dev/null || true
SP_OBJECT_ID="$(az ad sp show --id "$APP_ID" --query id -o tsv)"

print_step "Create GitHub federated credential"
FED_NAME="github-${GITHUB_REPO}-${GITHUB_BRANCH}"
FED_EXISTS="$(az ad app federated-credential list --id "$APP_ID" --query "[?name=='$FED_NAME'] | length(@)" -o tsv)"

if [[ "$FED_EXISTS" == "0" ]]; then
  FED_FILE="$(mktemp)"
  cat > "$FED_FILE" <<JSON
{
  "name": "$FED_NAME",
  "issuer": "https://token.actions.githubusercontent.com",
  "subject": "repo:${GITHUB_ORG}/${GITHUB_REPO}:ref:refs/heads/${GITHUB_BRANCH}",
  "audiences": ["api://AzureADTokenExchange"]
}
JSON

  az ad app federated-credential create --id "$APP_ID" --parameters "@$FED_FILE" --output none
  rm -f "$FED_FILE"
  echo "Federated credential created: $FED_NAME"
else
  echo "Federated credential already exists: $FED_NAME"
fi

print_step "Assign Contributor role on resource group"
SCOPE="/subscriptions/${SUBSCRIPTION_ID}/resourceGroups/${RESOURCE_GROUP}"
ASSIGNMENTS="$(az role assignment list --assignee-object-id "$SP_OBJECT_ID" --scope "$SCOPE" --query "[?roleDefinitionName=='Contributor'] | length(@)" -o tsv)"

if [[ "$ASSIGNMENTS" == "0" ]]; then
  az role assignment create \
    --assignee-object-id "$SP_OBJECT_ID" \
    --assignee-principal-type ServicePrincipal \
    --role Contributor \
    --scope "$SCOPE" \
    --output none
  echo "Role assignment created."
else
  echo "Role assignment already exists."
fi

TENANT_ID="$(az account show --query tenantId -o tsv)"

upsert_output AZURE_CLIENT_ID "$APP_ID"
upsert_output AZURE_TENANT_ID "$TENANT_ID"
upsert_output AZURE_SUBSCRIPTION_ID "$SUBSCRIPTION_ID"

show_outputs_path
print_step "Add these GitHub Secrets"
echo "AZURE_CLIENT_ID=$APP_ID"
echo "AZURE_TENANT_ID=$TENANT_ID"
echo "AZURE_SUBSCRIPTION_ID=$SUBSCRIPTION_ID"
echo "POSTGRES_CONNECTION_STRING=<value from .outputs.env>"

echo
echo "Add these GitHub Variables"
echo "AZURE_RESOURCE_GROUP=$RESOURCE_GROUP"
echo "AZURE_CONTAINERAPPS_ENV=$CONTAINERAPPS_ENV"
echo "AZURE_LOCATION=$LOCATION"
echo "AZURE_ACR_NAME=$ACR_NAME"
echo "AZURE_API_APP_NAME=$API_APP_NAME"
echo "AZURE_WEB_APP_NAME=$WEB_APP_NAME"
