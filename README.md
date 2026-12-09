# TestManager

Система управління тестуванням і баг-трекінгу для гейм-QA. Локальний клієнт-серверний застосунок: тестувальник описує вимоги та тест-кейси, створює тестові прогони, фіксує результати, оформлює дефекти й отримує звіти (Traceability Matrix та метрики).

Курсовий проєкт з дисципліни «Технології розроблення програмного забезпечення» (КПІ ім. Ігоря Сікорського, ФІОТ, кафедра ІСТ).

## Можливості

- Вимоги та їхній зв'язок із тест-кейсами.
- Ієрархія тест-наборів (вкладені набори) і тест-кейсів (кроки, очікуваний результат).
- Тестові прогони: версія білда, призначений тестувальник, вибір кейсів.
- Ручне виконання кейсів: результат Passed / Failed / Blocked.
- Баг-репорти: назва, опис, критичність, шлях до скриншота, лог, ігрові координати.
- Життєвий цикл дефекту: New → In Progress → Fixed → Verified, повторне відкриття (Reopen); недопустимі переходи блокуються (409 Conflict).
- Призначення розробника на дефект, ролі Тестувальник / Розробник.
- Скасування (Undo) зміни результату та зміни статусу дефекту.
- Звіти: Traceability Matrix (вимога – кейс – останній результат – дефекти, вимоги без покриття) і метрики (покриття вимог, щільність дефектів).

## Архітектура

```
TestManager.App  (Avalonia UI, MVVM)
      │  HTTP / JSON, http://localhost:5091
TestManager.Api  (ASP.NET Core Minimal API)
      │
TestManager      (Domain + шар репозиторіїв, EF Core)
      │
MySQL 8 (InnoDB), база qa_test_manager
```

| Проєкт | Призначення |
|---|---|
| `TestManager` | Доменна модель (`TestManager.Domain`) і шар доступу до даних (`TestManager.Data`, репозиторії, `TestManagerDbContext`) |
| `TestManager.Api` | Серверна частина: ендпоінти, DTO, історія команд |
| `TestManager.App` | Клієнтський застосунок; сам запускає Api у фоні та зупиняє його при виході |
| `DomainTestProject` | Тести NUnit: модульні (патерни) та інтеграційні (шар даних на реальній MySQL) |
| `database` | `schema.sql` (схема БД), `seed.sql` (необов'язкові демо-дані) |

### Застосовані патерни

| Патерн | Для чого використано |
|---|---|
| Composite | Дерево тест-наборів і кейсів (`ITestComponent`, `TestSuite`, `TestCase`) |
| Builder | Покрокове складання баг-репорту (`IBugReportBuilder`, `BugReportBuilder`) |
| State | Життєвий цикл дефекту (`IDefectState` та стани New, InProgress, Fixed, Verified) |
| Command | Дії зі скасуванням (`SetResultCommand`, `ChangeDefectStatusCommand`, `CommandHistory`) |
| Visitor | Звіти по дереву (`TraceabilityMatrixVisitor`, `MetricsVisitor`) |
| Repository | Ізоляція доступу до БД (`IRepository<T>`, `Repository<T>`, спеціалізовані репозиторії) |

## Вимоги до середовища

- Windows (клієнт).
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (для запуску з вихідного коду).
- MySQL 8 (сервер запущений локально).
- Visual Studio 2022 або Rider (за бажанням).

## Налаштування бази даних

1. Переконайся, що сервер MySQL запущений.
2. Створи базу та таблиці скриптом `database/schema.sql`:

   ```bash
   mysql -u root -p < database/schema.sql
   ```

3. (Необов'язково) Завантаж демо-дані:

   ```bash
   mysql -u root -p qa_test_manager < database/seed.sql
   ```

4. Задай рядок підключення в змінній середовища `TestManager` до запуску застосунку, наприклад:

   ```
   Server=localhost;Database=qa_test_manager;User=root;Password=ТВІЙ_ПАРОЛЬ;
   ```

   У PowerShell для поточного сеансу:

   ```powershell
   $env:TestManager = "Server=localhost;Database=qa_test_manager;User=root;Password=ТВІЙ_ПАРОЛЬ;"
   ```

   Якщо змінну не задано, використовується `Server=localhost;Database=qa_test_manager;User=root;Password=;`.

## Запуск

### Готовий застосунок

Запусти `TestManager.App.exe`. Серверна частина стартує автоматично у фоні (перевірка готовності: `GET /health`) і закривається разом із вікном застосунку.

### З вихідного коду

```bash
git clone <посилання на репозиторій>
cd TestManager
dotnet build
dotnet run --project TestManager.App
```

Api можна запустити й окремо (корисно для налагодження):

```bash
dotnet run --project TestManager.Api
```

Він слухає `http://localhost:5091`.

## Тестування

```bash
dotnet test
```

- Модульні тести патернів (Composite, Builder, State, Command, Visitor) не потребують бази даних.
- Інтеграційні тести `DataLayerTests` працюють на реальній MySQL у транзакціях, що відкочуються після кожного тесту, тому дані не залишаються в базі. Вони використовують ту саму змінну середовища `TestManager`.
- Тест `GetTree_And_SetResult_Are_Fast` перевіряє, що побудова дерева з 50 кейсів і збереження результату виконуються швидше за 1 с.

## Основні ендпоінти Api

| Група | Шлях |
|---|---|
| Вимоги | `/api/requirements` |
| Набори та кейси | `/api/suites`, `/api/cases` |
| Прогони та результати | `/api/runs`, `/api/results/{id}/status`, `/api/results/{id}/defects` |
| Дефекти | `/api/defects` |
| Користувачі | `/api/users` |
| Звіти | `/api/reports/traceability`, `/api/reports/metrics` |
| Скасування | `POST /api/history/undo` |
| Перевірка | `GET /health` |

## Обмеження

- Історія для Undo зберігається в пам'яті Api й очищується при його перезапуску.
- Скасовуються лише зміна результату та зміна статусу дефекту; призначення розробника не скасовується.
- Кейси та набори з історією виконання видалити не можна (409).
- Вкладення зберігаються як шлях до файлу або рядок координат, самі файли в БД не копіюються.

## Технології

C# / .NET 8, Avalonia UI + CommunityToolkit.Mvvm, ASP.NET Core Minimal API, Entity Framework Core + Pomelo.EntityFrameworkCore.MySql, MySQL 8, NUnit.
