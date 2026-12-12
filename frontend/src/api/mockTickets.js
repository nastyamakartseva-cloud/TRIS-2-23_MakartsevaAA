// Имитация базы данных на сервере
let mockItems = [
  {
    id: 1,
    number: 'П-001',
    title: 'Печать рекламных буклетов',
    productTypeId: 1,
    description: 'Печать рекламных буклетов для клиентов.',
    status: 'New'
  },
  {
    id: 2,
    number: 'П-002',
    title: 'Изготовление визиток',
    productTypeId: 2,
    description: 'Изготовление партии визитных карточек.',
    status: 'InProgress'
  }
]

let nextId = 3

// Задержка ответа сервера
function delay() {
  return new Promise(resolve => setTimeout(resolve, 500))
}

// Получение списка заказов
export async function mockGetTickets() {
  await delay()

  return {
    ok: true,
    status: 200,
    data: [...mockItems]
  }
}

// Создание заказа
export async function mockCreateTicket(body) {
  await delay()

  // Имитация ошибки сервера 500
  if (body.force500) {
    return {
      ok: false,
      status: 500,
      data: {
        message: 'Сервер не смог обработать запрос'
      }
    }
  }

  // Проверка короткого названия
  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      data: {
        message: 'Проверьте поля'
      }
    }
  }

  // Создание новой записи
  const item = {
    id: nextId,
    number: `П-${String(nextId).padStart(3, '0')}`,
    title: body.title,
    productTypeId: body.productTypeId,
    description: body.description,
    status: 'New'
  }

  mockItems.push(item)
  nextId += 1

  return {
    ok: true,
    status: 201,
    data: item
  }
}