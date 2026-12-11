<template>
  <main class="page">
    <h2>Вход в систему</h2>

    <form @submit.prevent="login">
      <div class="form-group">
        <label for="login">Логин:</label>
        <input
          id="login"
          v-model="loginValue"
          type="text"
          required
          autofocus
        />
      </div>

      <div class="form-group">
        <label for="password">Пароль:</label>
        <input
          id="password"
          v-model="password"
          type="password"
          required
        />
      </div>

      <button type="submit">Войти</button>
    </form>

    <p v-if="message">{{ message }}</p>
  </main>
</template>

<script setup>
import { ref } from 'vue'

const loginValue = ref('')
const password = ref('')
const message = ref('')

function login() {
  message.value = 'Форма входа заполнена. Авторизация будет реализована позже.'
}
</script>

<style scoped>
.page {
  padding: 20px;
}

form {
  max-width: 400px;
}

.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 15px;
}

input {
  padding: 10px;
  margin-top: 5px;
}

button {
  padding: 10px 20px;
  cursor: pointer;
}
</style>
