#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DEPLOY_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
REPO_ROOT="$(cd "$DEPLOY_DIR/../../.." && pwd)"
ENV_FILE="${ENV_FILE:-$DEPLOY_DIR/.env}"
OUTPUT_FILE="${OUTPUT_FILE:-$DEPLOY_DIR/.outputs.env}"

load_kv_file() {
  local file="$1"
  while IFS= read -r line || [[ -n "$line" ]]; do
    [[ -z "$line" ]] && continue
    [[ "$line" =~ ^[[:space:]]*# ]] && continue
    [[ "$line" != *=* ]] && continue

    local key="${line%%=*}"
    local value="${line#*=}"

    key="$(echo "$key" | xargs)"
    [[ -z "$key" ]] && continue

    # Remove optional surrounding quotes from value.
    if [[ "${value:0:1}" == "\"" && "${value: -1}" == "\"" ]]; then
      value="${value:1:${#value}-2}"
    elif [[ "${value:0:1}" == "'" && "${value: -1}" == "'" ]]; then
      value="${value:1:${#value}-2}"
    fi

    export "${key}=${value}"
  done < "$file"
}

if [[ -f "$ENV_FILE" ]]; then
  load_kv_file "$ENV_FILE"
else
  echo "Missing env file: $ENV_FILE"
  echo "Copy $DEPLOY_DIR/.env.example to $DEPLOY_DIR/.env and fill values."
  exit 1
fi

if [[ -f "$OUTPUT_FILE" ]]; then
  load_kv_file "$OUTPUT_FILE"
fi

print_step() {
  echo
  echo "==== $1 ===="
}

require_cmd() {
  if ! command -v "$1" >/dev/null 2>&1; then
    echo "Required command not found: $1"
    exit 1
  fi
}

require_var() {
  local name="$1"
  if [[ -z "${!name:-}" ]]; then
    echo "Required variable is missing: $name"
    exit 1
  fi
}

ensure_az_login() {
  if ! az account show >/dev/null 2>&1; then
    echo "Azure CLI is not logged in. Run: az login"
    exit 1
  fi
}

ensure_containerapp_extension() {
  az extension add --name containerapp --upgrade --allow-preview true >/dev/null
}

upsert_output() {
  local key="$1"
  local value="$2"
  touch "$OUTPUT_FILE"

  if grep -q "^${key}=" "$OUTPUT_FILE"; then
    sed -i.bak "s#^${key}=.*#${key}=${value//#/\\#}#" "$OUTPUT_FILE"
    rm -f "$OUTPUT_FILE.bak"
  else
    echo "${key}=${value}" >> "$OUTPUT_FILE"
  fi
}

show_outputs_path() {
  echo "Outputs saved in: $OUTPUT_FILE"
}
