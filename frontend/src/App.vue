
<script setup>
import { ref } from 'vue'

const activeScreen = ref('list')

const orders = ref([
  {
    id: 1,
    number: 'П-001',
    title: 'Печать рекламных буклетов',
    productTypeId: 1,
    status: 'New'
  },
  {
    id: 2,
    number: 'П-002',
    title: 'Изготовление визиток',
    productTypeId: 2,
    status: 'InProgress'
  }
])

const title = ref('')
const productTypeId = ref(1)
const description = ref('')
const login = ref('')
const password = ref('')
</script>

<template>
  <main class="container">
    <header class="header">
      <div>
        <h1>Печать тиража</h1>
        <p>Система учёта заказов типографии</p>
      </div>

      <nav>
        <button @click="activeScreen = 'list'">
          Список заказов
        </button>

        <button @click="activeScreen = 'create'">
          Создать заказ
        </button>

        <button @click="activeScreen = 'login'">
          Войти
        </button>
      </nav>
    </header>

    <section v-if="activeScreen === 'list'" class="orders">
      <h2>Список заказов</h2>

      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Название заказа</th>
            <th>ID вида изделия</th>
            <th>Статус</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="order in orders" :key="order.id">
            <td>{{ order.number }}</td>
            <td>{{ order.title }}</td>
            <td>{{ order.productTypeId }}</td>
            <td>
              <span :class="order.status">
                {{ order.status }}
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </section>

    <section v-else-if="activeScreen === 'create'" class="orders">
      <h2>Создание заказа</h2>

      <form @submit.prevent>
        <div class="form-group">
          <label for="title">Название заказа</label>
          <input
            id="title"
            v-model="title"
            type="text"
            minlength="5"
            maxlength="80"
            required
            autofocus
            placeholder="Введите название заказа"
          />
        </div>

        <div class="form-group">
          <label for="productTypeId">ID вида печатного изделия</label>
          <input
            id="productTypeId"
            v-model.number="productTypeId"
            type="number"
            min="1"
            required
          />
        </div>

        <div class="form-group">
          <label for="description">Описание заказа</label>
          <textarea
            id="description"
            v-model="description"
            minlength="10"
            maxlength="500"
            required
            placeholder="Введите описание заказа"
          ></textarea>
        </div>

        <button type="submit">Создать заказ</button>
      </form>
    </section>
    
    <section v-else-if="activeScreen === 'login'" class="orders">
    <h2>Вход в систему</h2>

    <form @submit.prevent>
      <div class="form-group">
        <label for="login">Логин</label>
        <input
          id="login"
          v-model="login"
          type="text"
          required
          placeholder="Введите логин"
          autofocus
        />
      </div>

      <div div class="form-group">
        <label for="password">Пароль</label>
          <input
          id="password"
          v-model="password"
          type="password"
          required
          placeholder="Введите пароль"
        />
      </div>

      <button type="submit">Войти</button>
    </form>
  </section>
</main>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  font-family: Arial, sans-serif;
  background: #f3f4f6;
  color: #222;
}

.container {
  max-width: 1100px;
  margin: 50px auto;
  padding: 30px;
}

.header {
  margin-bottom: 35px;
}

h1 {
  margin-bottom: 8px;
  font-size: 32px;
}

.header p {
  color: #777;
}

nav {
  display: flex;
  gap: 12px;
  margin-top: 25px;
}

button {
  padding: 12px 20px;
  border: none;
  border-radius: 6px;
  background: #333;
  color: white;
  cursor: pointer;
  font-size: 14px;
}

button:hover {
  background: #555;
}

.orders {
  background: white;
  padding: 25px;
  border-radius: 12px;
}

h2 {
  margin-top: 0;
}

table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

th, td {
  padding: 16px;
  border-bottom: 1px solid #eee;
}

th {
  background: #f8f8f8;
}

.New {
  color: #2563eb;
  font-weight: bold;
}

.InProgress {
  color: #d97706;
  font-weight: bold;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-bottom: 20px;
}

label {
  font-weight: bold;
}

input, textarea {
  padding: 12px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 15px;
  font-family: Arial, sans-serif;
}

textarea {
  min-height: 120px;
  resize: vertical;
}
</style>