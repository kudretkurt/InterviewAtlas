#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP

print_step "Container Apps"
az containerapp list --resource-group "$RESOURCE_GROUP" --query "[].{name:name,ingress:properties.configuration.ingress.external,fqdn:properties.configuration.ingress.fqdn}" -o table

print_step "PostgreSQL"
az postgres flexible-server list --resource-group "$RESOURCE_GROUP" --query "[].{name:name,state:state,version:version,sku:sku.name}" -o table

print_step "ACR"
az acr list --resource-group "$RESOURCE_GROUP" --query "[].{name:name,loginServer:loginServer,sku:sku.name}" -o table
