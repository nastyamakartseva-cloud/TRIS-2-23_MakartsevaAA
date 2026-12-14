# Лабораторные работы по дисциплине «РИС и Web»

**Студент:** Макарцева Анастасия Андреевна  
**Группа:** ТРИС-2-23

## Тема проекта

**Печать тиража**

Система управления заказами на печать тиража для учебной типографии «Принт-Сервис».

**Статус темы:** ждём утверждения. Лабораторные работы приняты, отдельное решение об утверждении темы не получено.

## Документы проекта

### Лабораторная работа №1
- [Заявка на тему](docs/project-proposal.md)
- [Требования](docs/lab-01-requirements.md)

### Лабораторная работа №2
- [Архитектура системы](docs/architecture.md)
- [Модель данных и ER-диаграмма](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица соответствия требований](docs/requirements-matrix.md)

## Технологический стек

- Vue 3
- Vue Router
- ASP.NET Core (.NET 10)
- Entity Framework Core
- PostgreSQL
- JWT

## ЛР3. Vue: каркас и экраны

Создано клиентское приложение на Vue 3. Подготовлены экраны:
- список заказов;
- создание заказа;
- вход в систему.

### Запуск frontend

```bash
cd frontend
npm install
npm run dev
```

## ЛР4. Vue: компоненты и маршрутизация

Приложение разделено на компоненты и страницы. Подключён Vue Router.

Маршруты:
- `/` — список заказов;
- `/new` — создание заказа;
- `/login` — вход в систему.

## ЛР5. Vue: форма и список в памяти

Реализовано создание заказов с помощью формы и `v-model`.

Добавлена проверка полей:
- название — от 5 до 80 символов;
- вид печатного изделия — целое число больше 0;
- описание — от 10 до 500 символов.

На начальном этапе новые заказы добавлялись в массив в памяти браузера.

## ЛР6. Vue: клиент API и mock

Создан API-модуль для получения и создания заказов. На этапе разработки реализован mock-сервер, имитирующий ответы настоящего API.

Добавлены состояния загрузки, ошибки и пустого списка, обработка ошибок 400, 500 и сетевых ошибок.

Адрес API задаётся через `VITE_API_BASE_URL` в файле `.env`.

В итоговой версии frontend работает с настоящим backend.

## ЛР7. ASP.NET Core: каркас Web API

Создан backend на ASP.NET Core.

Реализованы служебные endpoints:

- `GET /health` — проверка работоспособности приложения;
- `GET /info` — информация о приложении и среде выполнения.

Подключён Swagger для просмотра API. Созданы папки `Controllers`, `Services`, `Models`, `Data`. Добавлены интерфейс и реализация сервиса заказов, зарегистрированные через Dependency Injection.

### Запуск backend

```bash
cd backend
dotnet restore
dotnet run
```

Адрес API: http://localhost:5000

Swagger: http://localhost:5000/swagger

## Лабораторная работа №8 — REST API

Реализован REST API для работы с заказами на печать тиража.

**Технологии:** ASP.NET Core Web API, C#.

**Маршруты:**
- `GET /api/print-orders` — список заказов;
- `GET /api/print-orders/{id}` — заказ по ID;
- `POST /api/print-orders` — создание заказа;
- `PATCH /api/print-orders/{id}/assignee` — назначение исполнителя;
- `PATCH /api/print-orders/{id}/status` — изменение статуса.

**Реализовано:**
- проверка входных данных;
- обработка HTTP 400, 404, 409 и 500;
- безопасные ответы ProblemDetails;
- логирование непредвиденных ошибок;
- проверка бизнес-правил.

Отчёт: `docs/reports/lab-08.md`.

Коллекция API: `docs/api-collection/print-orders.postman_collection.json`.

## ЛР10. Entity Framework Core и PostgreSQL

Подключена база данных PostgreSQL через Entity Framework Core.

Реализованы:
- модели пользователей, видов печатной продукции и заказов;
- контекст базы данных;
- миграции EF Core;
- сохранение и получение заказов из PostgreSQL.

## ЛР11. Аутентификация и авторизация

Реализована JWT-аутентификация.

Проверка токена и прав выполняется на сервере ASP.NET Core.

Пароли хранятся в PostgreSQL в виде хэшей, созданных с помощью ASP.NET Identity PasswordHasher.

Роли пользователей:
- `Manager` — менеджер типографии, создаёт заказы;
- `ProductionManager` — руководитель производства, назначает исполнителей;
- `Printer` — печатник, изменяет статусы назначенных ему заказов.

Матрица прав: `docs/role-matrix.md`.

### Учебные учётные записи

| Логин | Пароль | Роль |
|---|---|---|
| manager | Manager123! | Manager |
| printer | Printer123! | Printer |
| production | Production123! | ProductionManager |

Указанные учётные данные предназначены только для учебного проекта.

## ЛР12. Сквозная сборка

Проверена совместная работа frontend, backend и PostgreSQL.

Выполнен сквозной сценарий:
1. Менеджер авторизуется в системе.
2. Менеджер создаёт заказ через интерфейс.
3. Руководитель производства назначает печатника.
4. Печатник авторизуется под своей учётной записью.
5. Печатник изменяет статус заказа на `InProgress`.
6. Одна и та же запись проверяется в интерфейсе, API и PostgreSQL.
7. После перезапуска API запись сохраняется.

Результат проверки:
- ID заказа: 6;
- номер заказа: 1006;
- статус: `InProgress`;
- ID исполнителя: 2.

Приёмочная проверка: `docs/acceptance-check.md`.

Известные ограничения: `docs/known-defects.md`.

Отчёт: `docs/reports/lab-12.md`.

## Полная инструкция по запуску проекта

### Требования

Для работы с проектом необходимы:
- Node.js и npm;
- .NET SDK 10;
- PostgreSQL;
- pgAdmin 4 (рекомендуется).

### Настройка базы данных

1. Запустить PostgreSQL.
2. Создать базу данных `print_service_ef_lab`.
3. Установить инструмент Entity Framework Core CLI:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

Если инструмент уже установлен, повторно устанавливать его не нужно.

### Настройка секретов backend

Перейти в папку `backend`:

```powershell
cd backend
```

Настроить локальные секреты через .NET User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=print_service_ef_lab;Username=postgres;Password=ВАШ_ПАРОЛЬ"

dotnet user-secrets set "Jwt:Key" "ВАШ_СЛУЧАЙНЫЙ_СЕКРЕТНЫЙ_КЛЮЧ_НЕ_МЕНЕЕ_32_СИМВОЛОВ"

dotnet user-secrets set "Jwt:Issuer" "PrintService"

dotnet user-secrets set "Jwt:Audience" "PrintServiceUsers"
```

В строке подключения указать имя пользователя и пароль PostgreSQL. JWT-ключ должен быть случайным и секретным. Секреты хранятся локально и не публикуются в Git.

### Применение миграций

Находясь в папке `backend`, выполнить:

```powershell
dotnet ef database update
```

Команда создаёт структуру таблиц в базе данных согласно миграциям проекта.

### Запуск backend

В первом терминале:

```powershell
cd backend
dotnet run
```

Backend: http://localhost:5000

Swagger: http://localhost:5000/swagger

### Запуск frontend

Во втором терминале:

```powershell
cd frontend
npm install
npm run dev
```

Frontend: http://localhost:5173

Для настройки адреса API используется файл `frontend/.env` с параметром:

```env
VITE_API_BASE_URL=http://localhost:5000
```

Пример настройки находится в `frontend/.env.example`.

### Проверка сборки

Проверка frontend:

```powershell
cd frontend
npm run build
```

Проверка backend:

```powershell
cd backend
dotnet build
```

### Известные ограничения

Во frontend пока отсутствуют элементы управления для назначения исполнителя и изменения статуса заказа. Эти операции проверяются через API.

Подробная информация находится в файле `docs/known-defects.md`.