# CinemaMicroOrm — ПР 3.2 (6)

Консольний застосунок на C# (.NET) для роботи з базою даних кінотеатру `CinemaDB` (MS SQL Server) з використанням технології **MicroORM (Dapper)**.

## Функціонал
- **CRUD-операції** над таблицею `Movies` (перегляд, додавання, оновлення, видалення).
- **JOIN-запит** — розклад сеансів із даними про фільм та зал (`Sessions` + `Movies` + `Cinemas_Hall`).
- **Фільтрація** — параметризований пошук фільмів за жанром (`WHERE Genre = @Genre`).
- **Агрегатні функції** — статистика продажів по фільмах (`COUNT`, `SUM`, `AVG`, `GROUP BY`).

## Структура проєкту
- `Connection.cs` — підключення до MS SQL Server (`CinemaDB`).
- `Models.cs` — моделі та DTO (`Movie`, `SessionScheduleDto`, `SalesStatisticsDto`) для автоматичного мапінгу через Dapper.
- `CinemaRepository.cs` — усі SQL-запити та CRUD-операції через методи `Query<T>()` та `Execute()`.
- `Program.cs` — консольне меню для взаємодії з користувачем.

## Запуск
```powershell
dotnet restore
dotnet run
```
