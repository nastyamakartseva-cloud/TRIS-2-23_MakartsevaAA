
-- Лабораторная работа №9
-- Схема базы данных проекта "Печать тиража"

-- Удаление старых таблиц для повторного запуска схемы
DROP TABLE IF EXISTS print_orders CASCADE;
DROP TABLE IF EXISTS product_types CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- Справочник видов печатных изделий
CREATE TABLE product_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Пользователи системы
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    login VARCHAR(50) NOT NULL UNIQUE,
    role VARCHAR(50) NOT NULL
);

-- Основная таблица заказов на печать
CREATE TABLE print_orders (
    id SERIAL PRIMARY KEY,
    number INTEGER NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL
        CHECK (char_length(title) BETWEEN 5 AND 80),
    description VARCHAR(500) NOT NULL
        CHECK (char_length(description) BETWEEN 10 AND 500),
    product_type_id INTEGER NOT NULL
        REFERENCES product_types(id),
    status TEXT NOT NULL
        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL
        REFERENCES users(id),
    assignee_user_id INTEGER
        REFERENCES users(id)
);

-- Индекс ускоряет фильтрацию заказов по статусу
CREATE INDEX print_orders_status_idx
ON print_orders(status);

-- Индекс ускоряет поиск заказов по виду печатного изделия
CREATE INDEX print_orders_product_type_id_idx
ON print_orders(product_type_id);
