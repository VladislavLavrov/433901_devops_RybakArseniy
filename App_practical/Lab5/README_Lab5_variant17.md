# Практическая работа №5 — вариант 17

Конфигурация повторяет структуру примера варианта 15, адаптированную для варианта 17.

## Архитектура
- Calculator: HTTP 5017, метрики `/metrics` на порту 5018.
- Calculator на сервере: порт 6017.
- Prometheus: серверный порт 15017, контейнерный порт 9090.
- Grafana: серверный порт 13017, контейнерный порт 3000.
- Docker-сеть мониторинга: `metrics-net-17`.

Контейнер Lab4 `web-app-calculator-jenkins-17` и порт 5217 не изменяются. Для Lab5 создаётся отдельный контейнер `web-app-calculator-lab5-17`.

## 1. Запуск приложения на сервере
Перед запуском проверьте порты:

```bash
sudo ss -ltnp | grep -E ':(6017|15017|13017)\b' || true
```

Соберите и запустите приложение:

```bash
docker compose up -d --build
docker compose ps
```

Приложение: http://93.88.178.186:6017

## 2. Пароль Grafana
На сервере создайте файл `.env`:

```bash
cp .env.example .env
nano .env
```

Укажите собственный длинный пароль в `GRAFANA_ADMIN_PASSWORD`. Не коммитьте `.env` в Git.

## 3. Запуск мониторинга
```bash
chmod +x scripts/*.sh
./scripts/start-monitoring.sh
```

Скрипт проверяет приложение, создаёт `metrics-net-17`, подключает к ней контейнер калькулятора и запускает Prometheus с Grafana.

## 4. Адреса
- Calculator: http://93.88.178.186:6017
- Prometheus: http://93.88.178.186:15017
- Prometheus Targets: http://93.88.178.186:15017/targets
- Prometheus Alerts: http://93.88.178.186:15017/alerts
- Grafana: http://93.88.178.186:13017

В Grafana логин `admin`, пароль — из `.env`.

## 5. Проверка метрик
Выполните несколько операций в калькуляторе, затем откройте Prometheus Targets. Задание `calculator-17` должно иметь состояние `UP`.

Примеры PromQL:

```promql
up{job="calculator-17"}
```

```promql
http_server_request_duration_seconds_count{job="calculator-17"}
```

```promql
http_server_request_duration_seconds_sum{job="calculator-17"}
```

## 6. Дашборд
Дашборд `Мониторинг калькулятора — вариант 17` загружается автоматически и содержит панели:
1. Среднее время выполнения.
2. Количество запросов.
3. Ошибки HTTP 5xx.

Источник данных Prometheus также создаётся автоматически: `http://prometheus:9090`.

## 7. Проверка оповещения
Оповещение `CalculatorTargetDown` срабатывает, если приложение недоступно более минуты.

```bash
docker stop web-app-calculator-lab5-17
```

Проверьте страницу Prometheus Alerts, дождитесь состояния Firing, затем восстановите приложение:

```bash
docker start web-app-calculator-lab5-17
```

После восстановления метрик правило должно вернуться в Normal. Для доставки сообщений на почту или в Telegram отдельно настраивается Alertmanager либо контактная точка Grafana.

## 8. Проверка состояния
```bash
./scripts/check-monitoring.sh
docker logs metrics-prometheus-17 --tail 50
docker logs metrics-grafana-17 --tail 50
```

## 9. Остановка
```bash
docker compose -f docker-compose.monitoring.yml down
docker compose down
```

Не используйте `down -v`, если хотите сохранить историю метрик и настройки Grafana.
