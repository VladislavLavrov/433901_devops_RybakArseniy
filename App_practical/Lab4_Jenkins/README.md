# Calculator — вариант 17

Учебное ASP.NET Core MVC приложение-калькулятор для практической работы по Jenkins и Docker.

## Стек
- .NET 8 / ASP.NET Core MVC
- Docker и Docker Compose
- Jenkins Pipeline
- GitHub

## Порты варианта 17
- Внутри контейнера: `5017`
- На хосте: `5217`
- Адрес после запуска: `http://localhost:5217`

## Локальный запуск
Из папки `Calculator/` выполните `dotnet restore`, затем `dotnet run`. Откройте `http://localhost:5017`.

## Docker Compose
Из корня репозитория выполните:
```bash
docker compose build
docker compose up -d
```
Откройте `http://localhost:5217`. Остановка: `docker compose down`.

## Перед сдачей
1. В `Calculator/Views/Shared/_Layout.cshtml` замените `[ФИО студента]` и `[Номер группы]` на свои данные.
2. Для этапа 9 измените в `Calculator/Views/Calculator/Index.cshtml` текст кнопки `Рассчитать` на `Вычислить результат`.
3. Выполните commit и push в GitHub.
4. Сохраните скриншоты Jenkins и работающего приложения для отчёта.

Jenkins-агент должен иметь Docker CLI, доступ к Docker Engine и Docker Compose v2 (`docker compose`).
