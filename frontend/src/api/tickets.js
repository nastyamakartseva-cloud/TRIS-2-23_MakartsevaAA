
import { getToken } from './auth.js'

const API_URL = import.meta.env.VITE_API_BASE_URL

// Общие заголовки авторизации
function getHeaders() {
  return {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${getToken()}`
  }
}

// Получение списка заказов
export async function getTickets() {
  const response = await fetch(`${API_URL}/api/print-orders`, {
    headers: getHeaders()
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
    headers: getHeaders(),
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    const error = new Error('Ошибка создания заказа')
    error.status = response.status
    throw error
  }

  return await response.json()
}

// Назначение исполнителя
export async function assignTicket(id, assigneeUserId) {
  const response = await fetch(
    `${API_URL}/api/print-orders/${id}/assignee`,
    {
      method: 'PATCH',
      headers: getHeaders(),
      body: JSON.stringify({ assigneeUserId })
    }
  )

  if (!response.ok) {
    const error = new Error('Ошибка назначения исполнителя')
    error.status = response.status
    throw error
  }

  return await response.json()
}

// Изменение статуса заказа
export async function changeTicketStatus(id, status) {
  const response = await fetch(
    `${API_URL}/api/print-orders/${id}/status`,
    {
      method: 'PATCH',
      headers: getHeaders(),
      body: JSON.stringify({ status })
    }
  )

  if (!response.ok) {
    const error = new Error('Ошибка изменения статуса')
    error.status = response.status
    throw error
  }

  return await response.json()
}

// Получение списка печатников
export async function getPrinters() {
  const response = await fetch(`${API_URL}/api/auth/printers`, {
    headers: getHeaders()
  })

  if (!response.ok) {
    const error = new Error('Ошибка получения списка исполнителей')
    error.status = response.status
    throw error
  }

  return await response.json()
}
