-- Лабораторная работа №9
-- Схема базы данных проекта "Печать тиража"

-- Удаление таблиц в порядке зависимостей
DROP TABLE IF EXISTS print_orders CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;
DROP TABLE IF EXISTS product_types CASCADE;

-- Справочник ролей
CREATE TABLE roles (
    code VARCHAR(50) PRIMARY KEY
);

INSERT INTO roles (code) VALUES
    ('Manager'),
    ('Printer'),
    ('ProductionManager');

-- Справочник статусов заказов
CREATE TABLE statuses (
    code VARCHAR(20) PRIMARY KEY
);

INSERT INTO statuses (code) VALUES
    ('New'),
    ('InProgress'),
    ('Closed'),
    ('Cancelled');

-- Виды печатных изделий
CREATE TABLE product_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Пользователи системы
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    login VARCHAR(50) NOT NULL UNIQUE,
    role VARCHAR(50) NOT NULL REFERENCES roles(code),
    password_hash VARCHAR(500) NOT NULL
);

-- Заказы на печать
CREATE TABLE print_orders (
    id SERIAL PRIMARY KEY,
    number INTEGER NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL
        CHECK (char_length(title) BETWEEN 5 AND 80),
    description VARCHAR(500) NOT NULL
        CHECK (char_length(description) BETWEEN 10 AND 500),
    product_type_id INTEGER NOT NULL
        REFERENCES product_types(id),
    status VARCHAR(20) NOT NULL
        REFERENCES statuses(code),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL
        REFERENCES users(id),
    assignee_user_id INTEGER
        REFERENCES users(id)
);

-- Индексы
CREATE INDEX print_orders_status_idx
ON print_orders(status);

CREATE INDEX print_orders_product_type_id_idx
ON print_orders(product_type_id);

CREATE INDEX users_role_idx
ON users(role);
