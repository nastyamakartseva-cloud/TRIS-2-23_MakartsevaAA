-- Лабораторная работа №9
-- SQL-запросы проекта "Печать тиража"

-- 1. Фильтрация заказов по статусу и сортировка по дате
SELECT number, title, status, created_at
FROM print_orders
WHERE status = 'New'
ORDER BY created_at DESC;


-- 2. JOIN: получение заказов вместе с названием вида печатного изделия
SELECT
    p.number,
    p.title,
    t.name AS product_type_name,
    p.status
FROM print_orders AS p
JOIN product_types AS t
    ON t.id = p.product_type_id
ORDER BY p.created_at DESC;


-- 3. GROUP BY: подсчёт количества заказов по каждому статусу
SELECT
    status,
    COUNT(*) AS order_count
FROM print_orders
GROUP BY status
ORDER BY status;


-- 4. Проверка ограничения CHECK.
-- Экспериментальный запрос: статус Done не разрешён.
-- Выполнять отдельно, ожидается ошибка ограничения CHECK.

-- INSERT INTO print_orders
--     (number, title, description, product_type_id, status,
--      created_by_user_id)
-- VALUES
--     (1099, 'Тестовый заказ',
--      'Проверка недопустимого статуса', 1, 'Done', 1);
