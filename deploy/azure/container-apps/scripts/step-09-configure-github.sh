#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd gh
require_var GITHUB_ORG
require_var GITHUB_REPO
require_var AZURE_CLIENT_ID
require_var AZURE_TENANT_ID
require_var AZURE_SUBSCRIPTION_ID
require_var POSTGRES_CONNECTION_STRING

REPO_REF="${GITHUB_ORG}/${GITHUB_REPO}"

print_step "Check GitHub auth"
gh auth status >/dev/null

print_step "Set GitHub Secrets"
printf '%s' "$AZURE_CLIENT_ID" | gh secret set AZURE_CLIENT_ID --repo "$REPO_REF"
printf '%s' "$AZURE_TENANT_ID" | gh secret set AZURE_TENANT_ID --repo "$REPO_REF"
printf '%s' "$AZURE_SUBSCRIPTION_ID" | gh secret set AZURE_SUBSCRIPTION_ID --repo "$REPO_REF"
printf '%s' "$POSTGRES_CONNECTION_STRING" | gh secret set POSTGRES_CONNECTION_STRING --repo "$REPO_REF"
printf '%s' "$SEED_ADMIN_EMAIL" | gh secret set SEED_ADMIN_EMAIL --repo "$REPO_REF"
printf '%s' "$SEED_ADMIN_PASSWORD" | gh secret set SEED_ADMIN_PASSWORD --repo "$REPO_REF"
printf '%s' "$SEED_MEMBER_EMAIL" | gh secret set SEED_MEMBER_EMAIL --repo "$REPO_REF"
printf '%s' "$SEED_MEMBER_PASSWORD" | gh secret set SEED_MEMBER_PASSWORD --repo "$REPO_REF"

print_step "Set GitHub Variables"
gh variable set AZURE_RESOURCE_GROUP --body "$RESOURCE_GROUP" --repo "$REPO_REF"
gh variable set AZURE_CONTAINERAPPS_ENV --body "$CONTAINERAPPS_ENV" --repo "$REPO_REF"
gh variable set AZURE_LOCATION --body "$LOCATION" --repo "$REPO_REF"
gh variable set AZURE_ACR_NAME --body "$ACR_NAME" --repo "$REPO_REF"
gh variable set AZURE_API_APP_NAME --body "$API_APP_NAME" --repo "$REPO_REF"
gh variable set AZURE_WEB_APP_NAME --body "$WEB_APP_NAME" --repo "$REPO_REF"

print_step "Done"
echo "GitHub repository configured: $REPO_REF"
