
import { ref } from 'vue'

const API_URL = import.meta.env.VITE_API_BASE_URL

function readUser() {
  const user = localStorage.getItem('user')
  return user ? JSON.parse(user) : null
}

// Текущий авторизованный пользователь
export const currentUser = ref(readUser())

// Вход в систему
export async function loginUser(login, password) {
  const response = await fetch(`${API_URL}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ login, password })
  })

  const data = await response.json()

  if (!response.ok) {
    throw new Error(data.message || 'Не удалось войти в систему')
  }

  localStorage.setItem('token', data.token)

  const user = {
    name: data.name,
    login: data.login,
    role: data.role
  }

  localStorage.setItem('user', JSON.stringify(user))
  currentUser.value = user

  return data
}

export function getToken() {
  return localStorage.getItem('token')
}

export function getUser() {
  return currentUser.value
}

// Выход из системы
export function logoutUser() {
  localStorage.removeItem('token')
  localStorage.removeItem('user')
  currentUser.value = null
}
