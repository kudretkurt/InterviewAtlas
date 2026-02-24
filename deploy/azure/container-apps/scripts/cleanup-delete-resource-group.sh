#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP

print_step "Delete resource group"
echo "About to delete resource group: $RESOURCE_GROUP"
read -r -p "Type DELETE to continue: " CONFIRM

if [[ "$CONFIRM" != "DELETE" ]]; then
  echo "Cancelled."
  exit 0
fi

az group delete --name "$RESOURCE_GROUP" --yes --no-wait

echo "Deletion started."
