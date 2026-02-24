#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

bash "$SCRIPT_DIR/step-01-bootstrap.sh"
bash "$SCRIPT_DIR/step-02-acr.sh"
bash "$SCRIPT_DIR/step-03-postgres.sh"
bash "$SCRIPT_DIR/step-04-containerapps-env.sh"
bash "$SCRIPT_DIR/step-05-build-and-push-images.sh"
bash "$SCRIPT_DIR/step-06-deploy-container-apps.sh"
bash "$SCRIPT_DIR/step-07-github-oidc.sh"
bash "$SCRIPT_DIR/step-08-smoke-test.sh"
# Optional if you want to configure GitHub repo settings from local CLI:
# bash "$SCRIPT_DIR/step-09-configure-github.sh"
