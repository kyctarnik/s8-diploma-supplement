# АИС «УчётМЦ» — серверное приложение

Веб-приложение (Blazor Server, .NET 8) поверх готовой базы данных «УчётМЦ»
(MS SQL Server 2022). Бизнес-правила учёта (контроль остатка, ведение остатков,
аудит) реализованы на уровне СУБД — приложение вызывает готовые процедуры,
функции и запросы через тонкий слой сервисов.

## Структура

- `src/UchetMC.Web/` — проект приложения:
  - `Data/` — `AppDbContext` (EF Core), `DbConnectionFactory` (Dapper), сущности;
  - `Services/` — `AuthService`, `ReferenceService`, `MaterialAssetService`,
    `MovementService`, `InventoryService`, `ReportService`;
  - `Pages/` — экранные формы и отчёты (М1–М9);
  - `Shared/` — `MainLayout`, `NavMenu` с гейтингом по ролям.
- `Часть_2.sql … Часть_4.sql` — БД из курсовой работы (схема, процедуры, права).
- `Часть_5.sql` — единственное расширение БД-слоя: процедуры инвентаризации.

## Запуск в Docker

```powershell
docker compose up -d --build          # поднять СУБД и приложение
docker compose --profile init run --rm db-init   # один раз: накатить скрипты БД
```

Приложение: <http://localhost:8080>. СУБД: `localhost,14333`.
Пароль `sa` — переменная окружения `SA_PASSWORD` (по умолчанию `Your_password123`).

> Скрипты содержат идентификаторы на кириллице. Если `sqlcmd` в контейнере
> неверно интерпретирует кодировку, выполните `Часть_2.sql … Часть_5.sql`
> по порядку из SSMS/Azure Data Studio, подключившись к `localhost,14333`.

## Запуск без Docker (разработка)

1. Поднимите MS SQL Server 2022 и выполните скрипты `Часть_2…5.sql`.
2. Проверьте строку подключения `ConnectionStrings:УчётМЦ` в
   `src/UchetMC.Web/appsettings.json`.
3. Запустите:

```powershell
dotnet run --project src/UchetMC.Web
```

## Учётные записи (демо из курсовой)

| Логин | Пароль      | Роль                |
|-------|-------------|---------------------|
| admin | Admin#2026  | Администратор       |
| buh   | Buh#2026    | Бухгалтер-оператор  |
| mol   | Mol#2026    | МОЛ                 |

Пароль сверяется параметрически через `HASHBYTES('SHA2_256', @password)`.
