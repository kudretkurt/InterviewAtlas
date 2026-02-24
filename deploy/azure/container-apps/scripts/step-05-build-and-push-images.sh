#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
# shellcheck disable=SC1091
source "$SCRIPT_DIR/common.sh"

require_cmd az
ensure_az_login
require_var RESOURCE_GROUP
require_var ACR_NAME
require_var API_IMAGE_REPO
require_var WEB_IMAGE_REPO

if [[ -z "${ACR_LOGIN_SERVER:-}" ]]; then
  ACR_LOGIN_SERVER="$(az acr show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query loginServer -o tsv)"
  upsert_output ACR_LOGIN_SERVER "$ACR_LOGIN_SERVER"
fi

if [[ -z "${ACR_USERNAME:-}" ]]; then
  ACR_USERNAME="$(az acr credential show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query username -o tsv)"
  upsert_output ACR_USERNAME "$ACR_USERNAME"
fi

if [[ -z "${ACR_PASSWORD:-}" ]]; then
  ACR_PASSWORD="$(az acr credential show --resource-group "$RESOURCE_GROUP" --name "$ACR_NAME" --query 'passwords[0].value' -o tsv)"
  upsert_output ACR_PASSWORD "$ACR_PASSWORD"
fi

if [[ -z "${IMAGE_TAG:-}" || "$IMAGE_TAG" == "dev-local" ]]; then
  IMAGE_TAG="$(date -u +%Y%m%d%H%M%S)"
fi

API_IMAGE="${ACR_LOGIN_SERVER}/${API_IMAGE_REPO}:${IMAGE_TAG}"
WEB_IMAGE="${ACR_LOGIN_SERVER}/${WEB_IMAGE_REPO}:${IMAGE_TAG}"

USE_ACR_BUILD="${USE_ACR_BUILD:-0}"
FORCE_LOCAL_PUSH="${FORCE_LOCAL_PUSH:-0}"

push_with_retry() {
  local image="$1"
  local attempt

  for attempt in 1 2 3; do
    if docker push "$image"; then
      return 0
    fi
    echo "Push failed for $image (attempt $attempt/3). Retrying..."
    sleep $((attempt * 10))
  done

  return 1
}

build_with_buildx_push() {
  if ! command -v docker >/dev/null 2>&1; then
    return 1
  fi
  if ! docker buildx version >/dev/null 2>&1; then
    return 1
  fi

  print_step "Using docker buildx --push"
  az acr login --name "$ACR_NAME"

  set +e
  docker buildx build \
    --platform linux/amd64 \
    -f "$REPO_ROOT/src/InterviewAtlas.API/Dockerfile" \
    -t "$API_IMAGE" \
    --push \
    "$REPO_ROOT"
  local api_exit=$?

  docker buildx build \
    --platform linux/amd64 \
    -f "$REPO_ROOT/src/InterviewAtlas.Web/Dockerfile" \
    -t "$WEB_IMAGE" \
    --push \
    "$REPO_ROOT"
  local web_exit=$?
  set -e

  if [[ $api_exit -eq 0 && $web_exit -eq 0 ]]; then
    return 0
  fi

  echo "docker buildx --push failed (API=$api_exit, WEB=$web_exit)."
  return 1
}

build_with_acr_tasks() {
  print_step "Using az acr build (ACR Tasks)"
  set +e
  az acr build \
    --registry "$ACR_NAME" \
    --image "${API_IMAGE_REPO}:${IMAGE_TAG}" \
    --file "$REPO_ROOT/src/InterviewAtlas.API/Dockerfile" \
    "$REPO_ROOT" \
    --output none
  local api_exit=$?

  if [[ $api_exit -ne 0 ]]; then
    set -e
    echo "ACR Tasks build failed for API."
    return 1
  fi

  az acr build \
    --registry "$ACR_NAME" \
    --image "${WEB_IMAGE_REPO}:${IMAGE_TAG}" \
    --file "$REPO_ROOT/src/InterviewAtlas.Web/Dockerfile" \
    "$REPO_ROOT" \
    --output none
  local web_exit=$?
  set -e

  if [[ $web_exit -ne 0 ]]; then
    echo "ACR Tasks build failed for WEB."
    return 1
  fi

  return 0
}

build_with_local_push() {
  require_cmd docker

  print_step "Using local linux/amd64 build + docker push"
  az acr login --name "$ACR_NAME" || true
  echo "$ACR_PASSWORD" | docker login "$ACR_LOGIN_SERVER" --username "$ACR_USERNAME" --password-stdin || true

  docker buildx create --name ia-builder --use >/dev/null 2>&1 || true
  docker buildx inspect --bootstrap >/dev/null 2>&1 || true

  docker buildx build \
    --platform linux/amd64 \
    -f "$REPO_ROOT/src/InterviewAtlas.API/Dockerfile" \
    -t "$API_IMAGE" \
    --load \
    "$REPO_ROOT"

  docker buildx build \
    --platform linux/amd64 \
    -f "$REPO_ROOT/src/InterviewAtlas.Web/Dockerfile" \
    -t "$WEB_IMAGE" \
    --load \
    "$REPO_ROOT"

  push_with_retry "$API_IMAGE"
  push_with_retry "$WEB_IMAGE"
}

print_step "Build and push images as linux/amd64"
if [[ "$FORCE_LOCAL_PUSH" == "1" ]]; then
  build_with_local_push
elif [[ "$USE_ACR_BUILD" == "1" ]]; then
  if ! build_with_acr_tasks; then
    echo "ACR Tasks unavailable. Falling back to local build + push."
    build_with_local_push
  fi
else
  if ! build_with_buildx_push; then
    if ! build_with_acr_tasks; then
      echo "Both buildx --push and ACR Tasks failed. Falling back to local build + push."
      build_with_local_push
    fi
  fi
fi

upsert_output IMAGE_TAG "$IMAGE_TAG"
upsert_output API_IMAGE "$API_IMAGE"
upsert_output WEB_IMAGE "$WEB_IMAGE"

show_outputs_path
print_step "Done"
echo "API_IMAGE=$API_IMAGE"
echo "WEB_IMAGE=$WEB_IMAGE"
echo "Continue with: step-06-deploy-container-apps.sh"
