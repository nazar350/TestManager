# TestManager

Система управління тестуванням для гейм-QA: вимоги, тест-сьюти та кейси,
тестові прогони, баг-репорти з вкладеннями, життєвий цикл дефектів,
матриця простежуваності та метрики покриття.

## Можливості
- Ієрархія тест-сьютів і кейсів, прив'язка кейсів до вимог
- Прогони на конкретному білді, результати Passed / Failed / Blocked
- Баг-репорти зі скріншотами, логами та ігровими координатами
- Життєвий цикл дефекту: New → In Progress → Fixed → Verified (з Reopen)
- Звіти: матриця простежуваності, покриття вимог, щільність дефектів
- Скасування останньої дії

## Технології
C#, .NET, Avalonia UI (MVVM), ASP.NET Core Minimal API,
Entity Framework Core + MySQL 8, NUnit.

## Архітектура
Клієнт (`TestManager.App`) звертається до серверної частини
(`TestManager.Api`) по HTTP/JSON на localhost, сервер працює з MySQL
через шар репозиторіїв. Клієнт сам запускає Api у фоні.

Патерни: Composite, Builder, State, Command, Visitor, Repository.

## Структура
- `TestManager/Domain` - доменні класи та патерни
- `TestManager/Data` - контекст EF Core і репозиторії
- `TestManager.Api` - ендпоінти
- `TestManager.App` - клієнтський застосунок
- `DomainTestProject` - модульні та інтеграційні тести
- `database` - SQL-скрипти (`schema.sql`, `seed.sql`)

## Запуск
1. Встановити .NET SDK та MySQL 8.
2. Виконати `database/schema.sql` у MySQL.
3. Задати змінну середовища `TESTMANAGER_DB`, наприклад:
   `Server=localhost;Database=qa_test_manager;User=root;Password=...;`
4. Зібрати рішення та запустити `TestManager.App`
   (Api підніметься автоматично на http://localhost:5091).

## Тести
`dotnet test`. Інтеграційні тести потребують змінної `TESTMANAGER_DB`
і виконуються в транзакціях, які відкочуються.
