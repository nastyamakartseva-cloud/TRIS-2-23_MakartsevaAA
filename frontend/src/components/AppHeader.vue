
<template>
  <header class="app-header">
    <h1>Печать тиража</h1>

    <nav>
      <router-link to="/">Список заказов</router-link>

      <router-link
        v-if="currentUser?.role === 'Manager'"
        to="/new"
      >
        Создать заказ
      </router-link>

      <router-link v-if="!currentUser" to="/login">
        Вход
      </router-link>

      <template v-if="currentUser">
        <span>
          {{ currentUser.name }} ({{ currentUser.role }})
        </span>

        <button @click="logout">
          Выйти
        </button>
      </template>
    </nav>
  </header>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { currentUser, logoutUser } from '../api/auth.js'

const router = useRouter()

function logout() {
  logoutUser()
  router.push('/login')
}
</script>

<style scoped>
.app-header {
  background-color: #2c3e50;
  color: white;
  padding: 20px;
  margin-bottom: 25px;
}

h1 {
  margin: 0 0 15px;
}

nav {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 20px;
}

nav a {
  color: white;
  text-decoration: none;
}

nav a:hover {
  text-decoration: underline;
}

nav a.router-link-active {
  font-weight: bold;
  text-decoration: underline;
}

button {
  padding: 6px 12px;
  cursor: pointer;
}
</style>
