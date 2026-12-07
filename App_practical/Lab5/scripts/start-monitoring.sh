#!/usr/bin/env bash
set -euo pipefail
APP_CONTAINER="${APP_CONTAINER:-web-app-calculator-lab5-17}"
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

if [[ ! -f .env ]]; then
  echo "Не найден .env. Выполните: cp .env.example .env"
  echo "Задайте GRAFANA_ADMIN_PASSWORD в файле .env."
  exit 1
fi
if ! docker inspect "$APP_CONTAINER" >/dev/null 2>&1; then
  echo "Контейнер '$APP_CONTAINER' не найден. Сначала выполните: docker compose up -d --build"
  exit 1
fi
if ! docker network inspect metrics-net-17 >/dev/null 2>&1; then
  docker network create metrics-net-17 >/dev/null
  echo "Создана сеть metrics-net-17."
fi
if ! docker inspect "$APP_CONTAINER" --format '{{json .NetworkSettings.Networks}}' | grep -q '"metrics-net-17"'; then
  docker network connect metrics-net-17 "$APP_CONTAINER"
  echo "Контейнер подключён к metrics-net-17."
fi
docker compose -f docker-compose.monitoring.yml config >/dev/null
docker compose -f docker-compose.monitoring.yml up -d
echo "Prometheus: http://93.88.178.186:15017"
echo "Grafana:    http://93.88.178.186:13017"
echo "Targets:    http://93.88.178.186:15017/targets"
