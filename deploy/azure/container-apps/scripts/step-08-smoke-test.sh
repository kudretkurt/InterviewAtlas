#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd curl
require_var API_URL
require_var WEB_URL

print_step "Smoke test Web"
WEB_STATUS="$(curl -ksS -o /dev/null -w "%{http_code}" "$WEB_URL")"
echo "WEB_STATUS=$WEB_STATUS ($WEB_URL)"

print_step "Smoke test API Swagger"
API_STATUS="$(curl -ksS -o /dev/null -w "%{http_code}" "$API_URL/swagger/index.html")"
echo "API_STATUS=$API_STATUS ($API_URL/swagger/index.html)"

if [[ "$WEB_STATUS" -lt 200 || "$WEB_STATUS" -ge 400 ]]; then
  echo "Web smoke test failed with status: $WEB_STATUS"
  exit 1
fi

if [[ "$API_STATUS" -lt 200 || "$API_STATUS" -ge 400 ]]; then
  echo "API smoke test failed with status: $API_STATUS"
  exit 1
fi

print_step "Done"
echo "WEB_URL=$WEB_URL"
echo "API_URL=$API_URL"
