import {
  mockGetTickets,
  mockCreateTicket
} from './mockTickets.js'

// true — используем mock
// false — используем настоящий сервер
const USE_MOCK = true

const API_URL = import.meta.env.VITE_API_BASE_URL

// Обработка ответа mock-сервера
function handleMockResponse(response) {
  if (!response.ok) {
    const error = new Error(response.data.message)
    error.status = response.status
    throw error
  }

  return response.data
}

// Получение списка заказов
export async function getTickets() {
  if (USE_MOCK) {
    const response = await mockGetTickets()
    return handleMockResponse(response)
  }

  const response = await fetch(`${API_URL}/api/print-orders`)

  if (!response.ok) {
    const error = new Error('Ошибка получения заказов')
    error.status = response.status
    throw error
  }

  return await response.json()
}

// Создание заказа
export async function createTicket(body) {
  if (USE_MOCK) {
    const response = await mockCreateTicket(body)
    return handleMockResponse(response)
  }

  const response = await fetch(`${API_URL}/api/print-orders`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    const error = new Error('Ошибка создания заказа')
    error.status = response.status
    throw error
  }

  return await response.json()
}