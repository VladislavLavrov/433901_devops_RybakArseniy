#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"
echo "=== Контейнеры мониторинга ==="
docker compose -f docker-compose.monitoring.yml ps
echo "=== Prometheus ==="
curl -fsS http://127.0.0.1:15017/-/ready >/dev/null && echo "Prometheus готов."
echo "=== Grafana ==="
curl -fsS http://127.0.0.1:13017/api/health
echo
