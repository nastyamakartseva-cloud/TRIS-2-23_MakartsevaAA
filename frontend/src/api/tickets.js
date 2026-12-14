
import { getToken } from './auth.js'

const API_URL = import.meta.env.VITE_API_BASE_URL

// Получение списка заказов
export async function getTickets() {
  const response = await fetch(`${API_URL}/api/print-orders`, {
    headers: {
      'Authorization': `Bearer ${getToken()}`
    }
  })

  if (!response.ok) {
    const error = new Error('Ошибка получения заказов')
    error.status = response.status
    throw error
  }

  return await response.json()
}

// Создание заказа
export async function createTicket(body) {
  const response = await fetch(`${API_URL}/api/print-orders`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${getToken()}`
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
