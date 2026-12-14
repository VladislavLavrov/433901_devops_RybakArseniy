# MetalEnergy — вариант 16

Учебное контейнерное веб-приложение для расчёта энергетической эффективности нагревательных печей.

## Состав проекта

- `src/MetalEnergy.Web` — ASP.NET Core Web API и веб-интерфейс.
- `tests/MetalEnergy.Tests` — модульные тесты расчётного алгоритма.
- `database/init/001_init.sql` — начальная схема MariaDB.
- `Dockerfile` — многоэтапная сборка приложения.
- `docker-compose.yml` — запуск приложения и MariaDB.
- `.github/workflows/ci-cd.yml` — CI/CD через GitHub Actions с публикацией образа в GHCR.

## Расчётная модель

Используется упрощённая удельная теплоёмкость стали `c = 0,46 кДж/(кг·°C)`:

- полезная теплота: `Qмет = m × c × (Tкон − Tнач) / 1000`, МДж;
- энергия топлива: `Eтопл = V × H`, МДж;
- КПД: `η = Qмет / Eтопл × 100`, %;
- удельный расход: `e = Eтопл / (m / 1000)`, МДж/т;
- оценочные потери: `Qпот = Eтопл − Qмет`, МДж.

Это учебная модель, не заменяющая инженерный расчёт реальной печи.

## Локальный запуск

Требования: Docker Engine и Docker Compose plugin.

1. Скопируйте `.env.example` в `.env` и задайте собственные пароли.
2. Выполните:

```bash
docker compose up --build -d
```

3. Откройте `http://localhost:8080`.
4. Проверьте подключение к БД:

```bash
curl http://localhost:8080/api/health
```

Ожидаемый ответ при доступной БД: `{"status":"ok","database":"connected"}`.

Остановка: `docker compose down`. Для удаления данных вместе с томом: `docker compose down -v`.

SQL-скрипты выполняются MariaDB при первичной инициализации пустого тома. Если том уже создан, скрипты автоматически повторно не запускаются.

## Тестирование

При установленном .NET 8 SDK:

```bash
dotnet test tests/MetalEnergy.Tests/MetalEnergy.Tests.csproj --configuration Release
```

## GitHub Actions

Загрузите проект в репозиторий GitHub с веткой `main`. Pull Request запускает восстановление зависимостей и тесты. Push в `main` после успешных тестов собирает Docker-образ и публикует его в GitHub Container Registry. Используется встроенный `GITHUB_TOKEN` с разрешением `packages: write`.

Теги: `latest` и `sha-<короткий-хеш-коммита>`. Имя образа: `ghcr.io/<владелец>/<репозиторий>` в нижнем регистре.

## API

- `GET /api/health` — проверка доступности MariaDB.
- `GET /api/calculations` — последние 20 расчётов.
- `GET /api/calculations/{id}` — получение расчёта по ID.
- `POST /api/calculations` — проверка, расчёт и сохранение.

Пример POST:

```json
{
  "chargeMassKg": 1000,
  "initialTempC": 20,
  "finalTempC": 820,
  "fuelConsumptionM3": 100,
  "fuelHeatingValueMjM3": 10,
  "heatingDurationHours": 2.5
}
```

Не добавляйте `.env` в Git. В промышленной среде следует использовать секрет-хранилище, TLS, отдельные учётные записи и управляемую процедуру обновления схемы БД.
