# Модель данных

## Словарь проекта

| Термин курса | Термин моего проекта |
|---|---|
| Ticket | PrintOrder — заказ на печать тиража |
| Site | ProductType — вид печатного изделия |
| User | User — пользователь системы (менеджер, руководитель производства или печатник) |

## Основные сущности

- `PrintOrder` — главный объект системы, заказ на печать тиража.
- `ProductType` — справочник видов печатных изделий.
- `User` — пользователь системы.

## Структура таблиц

### 1. PrintOrder — заказ на печать

| Поле | Тип данных | Назначение |
|---|---|---|
| `id` | integer | Первичный ключ (PK) |
| `number` | integer | Уникальный номер заказа |
| `title` | varchar(80) | Заголовок заказа |
| `description` | varchar(500) | Описание заказа |
| `status` | varchar(20) | Текущий статус заказа |
| `productTypeId` | integer | Внешний ключ (FK) на ProductType |
| `createdByUserId` | integer | Внешний ключ (FK) на User — создатель |
| `assigneeUserId` | integer, NULL | Внешний ключ (FK) на User — назначенный печатник |

### 2. ProductType — вид печатного изделия

| Поле | Тип данных | Назначение |
|---|---|---|
| `id` | integer | Первичный ключ (PK) |
| `name` | varchar(100) | Название вида изделия |

### 3. User — пользователь

| Поле | Тип данных | Назначение |
|---|---|---|
| `id` | integer | Первичный ключ (PK) |
| `name` | varchar(100) | Имя пользователя |
| `login` | varchar(100) | Логин пользователя |
| `role` | varchar(30) | Роль пользователя |

## Связи между сущностями

1. Один `ProductType` может быть связан со многими `PrintOrder`. Каждый заказ относится к одному виду изделия. Связь 1:N.
2. Один `User` может создать много `PrintOrder`. Каждый заказ имеет одного создателя. Связь 1:N.
3. Один `User` может быть назначен на многие `PrintOrder`. У заказа может быть один назначенный печатник или не быть его на момент создания. Связь 1:N, назначение необязательно.

## Проверка третьей нормальной формы (3НФ)

Название вида печатного изделия хранится в таблице `ProductType` один раз. В таблице `PrintOrder` хранится только внешний ключ `productTypeId`, который ссылается на соответствующую запись справочника. При изменении названия вида изделия достаточно изменить одну запись в `ProductType`. Это исключает дублирование названий в заказах и соответствует принципу третьей нормальной формы.

```mermaid
erDiagram
    PRODUCT_TYPE ||--o{ PRINT_ORDER : "вид изделия"
    USER ||--o{ PRINT_ORDER : "создает"
    USER o|--o{ PRINT_ORDER : "назначается"

    PRODUCT_TYPE {
        int id PK
        varchar name
    }

    USER {
        int id PK
        varchar name
        varchar login
        varchar role
    }

    PRINT_ORDER {
        int id PK
        int number
        varchar title
        varchar description
        varchar status
        int productTypeId FK
        int createdByUserId FK
        int assigneeUserId FK
    }
```
