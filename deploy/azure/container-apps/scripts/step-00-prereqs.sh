#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

print_step "Check required CLIs"
require_cmd az
require_cmd docker

if command -v gh >/dev/null 2>&1; then
  echo "gh: found (optional, used by step-09-configure-github.sh)"
else
  echo "gh: not found (optional)"
fi

print_step "Azure account"
ensure_az_login
az account show --query "{name:name,id:id,tenantId:tenantId}" -o table

print_step "Done"
echo "You can continue with step-01-bootstrap.sh"
