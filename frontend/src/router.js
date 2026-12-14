
import { createRouter, createWebHistory } from 'vue-router'

import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { getUser } from './api/auth.js'

const routes = [
  {
    path: '/',
    component: TicketList,
    meta: { requiresAuth: true }
  },
  {
    path: '/new',
    component: TicketNew,
    meta: {
      requiresAuth: true,
      roles: ['Manager']
    }
  },
  {
    path: '/login',
    component: Login
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Проверка доступа перед открытием страницы
router.beforeEach((to) => {
  const user = getUser()

  if (to.meta.requiresAuth && !user) {
    return '/login'
  }

  if (to.meta.roles && (!user || !to.meta.roles.includes(user.role))) {
    return '/'
  }

  if (to.path === '/login' && user) {
    return '/'
  }
})

export default router
