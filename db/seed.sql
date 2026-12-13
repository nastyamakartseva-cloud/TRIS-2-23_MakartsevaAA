-- Лабораторная работа №9
-- Учебные данные для проекта "Печать тиража"

-- Очистка учебных таблиц перед повторным заполнением
TRUNCATE TABLE print_orders, product_types, users
RESTART IDENTITY CASCADE;

-- Добавление пользователей
INSERT INTO users (name, login, role)
VALUES
    ('Анна Смирнова', 'manager', 'Manager'),
    ('Иван Петров', 'printer', 'Printer');

-- Добавление видов печатных изделий
INSERT INTO product_types (name)
VALUES
    ('Рекламные буклеты'),
    ('Визитки');

-- Добавление заказов с четырьмя статусами
INSERT INTO print_orders
    (number, title, description, product_type_id, status,
     created_by_user_id, assignee_user_id)
VALUES
    (1001, 'Печать рекламных буклетов',
     'Печать рекламных буклетов тиражом 300 экземпляров',
     1, 'New', 1, NULL),

    (1002, 'Изготовление визиток',
     'Изготовление партии визитных карточек для компании',
     2, 'InProgress', 1, 2),

    (1003, 'Печать каталога продукции',
     'Печать каталога продукции с цветными иллюстрациями',
     1, 'Closed', 1, 2),

    (1004, 'Изготовление листовок',
     'Изготовление рекламных листовок для распространения',
     1, 'Cancelled', 2, NULL);
