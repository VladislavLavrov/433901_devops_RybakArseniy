# Практическая работа №5 — Prometheus и Grafana

Проект: ASP.NET Core Calculator (.NET 8), OpenTelemetry, Prometheus и Grafana.

## Состав проекта

- `Calculator/` — веб-приложение ASP.NET Core.
- `prometheus/config/prometheus.yml` — конфигурация сбора метрик.
- `prometheus/rules/alerts.yml` — правила оповещений Prometheus.
- `grafana/provisioning/datasources/` — автоматическое подключение Prometheus как источника данных Grafana.
- `grafana/provisioning/dashboards/` — конфигурация загрузки дашборда.
- `grafana/dashboards/` — панели времени ответа, числа запросов, ошибок и доступности приложения.
- `docker-compose.yml` — запуск приложения, Prometheus и Grafana.

## Требования

- Docker Desktop с Docker Compose.
- Интернет при первом запуске для загрузки Docker-образов.
- .NET 8 SDK и Visual Studio 2022, если требуется локальная сборка приложения.

## Запуск

Открой терминал в папке `Lab5` и выполни:

```bash
docker compose up -d --build
```

Проверить контейнеры:

```bash
docker compose ps
```

Посмотреть логи:

```bash
docker compose logs -f calculator
docker compose logs -f prometheus
docker compose logs -f grafana
```

## Адреса

| Сервис | Адрес |
|---|---|
| Calculator | http://localhost:5218 |
| Метрики Calculator | http://localhost:5218/metrics |
| Prometheus | http://localhost:9090 |
| Prometheus Targets | http://localhost:9090/targets |
| Prometheus Alerts | http://localhost:9090/alerts |
| Grafana | http://localhost:3000 |

Вход в Grafana при первом запуске: `admin` / `admin`. При первом входе Grafana может предложить сменить пароль.

## Проверка метрик

1. Открой Calculator и выполни несколько арифметических операций.
2. Открой `http://localhost:5218/metrics`. Должен отображаться текстовый набор метрик Prometheus.
3. Открой `http://localhost:9090/targets`. Цель `aspnet-core-app` должна иметь состояние `UP`.
4. В Prometheus можно выполнить запросы:
   - `up{job="aspnet-core-app"}`
   - `http_server_request_duration_seconds_count`
   - `http_server_request_duration_seconds_sum`
5. В Grafana открой Dashboards → Lab5 → `ASP.NET Core Calculator — мониторинг`. Источник данных Prometheus добавляется автоматически.

## Оповещения

Правила находятся в `prometheus/rules/alerts.yml` и загружаются Prometheus автоматически:

- `CalculatorApplicationDown` — приложение недоступно более одной минуты.
- `HighResponseTime` — среднее время ответа выше 0.5 секунды в течение одной минуты.
- `HighServerErrorRate` — более пяти ответов HTTP 5xx за пять минут.

Состояние правил доступно на странице `http://localhost:9090/alerts`.

Проверка оповещения о недоступности:
1. Выполни `docker compose stop calculator`.
2. Подожди не менее одной минуты и обнови страницу Prometheus Alerts.
3. Правило `CalculatorApplicationDown` должно перейти в состояние Firing.
4. Верни приложение командой `docker compose start calculator`.
5. После восстановления метрик оповещение перейдёт в состояние Normal.

Это проверяет срабатывание правила в Prometheus. Для отправки уведомлений на почту или в Telegram дополнительно настраивается Alertmanager либо контактная точка Grafana.

## Остановка

```bash
docker compose down
```

Данные Prometheus и Grafana сохраняются в Docker volumes. Команда `docker compose down -v` удаляет эти volumes и историю метрик.

## Скриншоты для отчёта

После фактического запуска сделай скриншоты:

1. `appsettings.json` в Visual Studio.
2. `appsettings.Development.json` в Visual Studio.
3. `docker-compose.yml`.
4. `prometheus.yml`.
5. Настройки источника данных Prometheus в Grafana.
6. Список источников данных Grafana.
7. Дашборд Grafana.
8. Настройка панели среднего времени выполнения.
9. Настройка панели количества запросов.
10. Настройка панели ошибок.
11. Страница Prometheus Alerts с правилами.

Скриншоты должны показывать фактический запуск и настройки на твоём компьютере.
