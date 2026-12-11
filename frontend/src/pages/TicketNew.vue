<template>
  <main class="page">
    <h2>Создание заказа</h2>

    <form @submit.prevent="submitForm">
      <div class="form-group">
        <label for="title">Название заказа:</label>
        <input
          id="title"
          v-model="title"
          type="text"
          minlength="5"
          maxlength="80"
          required
          autofocus
        />
      </div>

      <div class="form-group">
        <label for="productTypeId">Вид печатного изделия:</label>
        <select id="productTypeId" v-model="productTypeId" required>
          <option value="1">Буклеты</option>
          <option value="2">Визитки</option>
        </select>
      </div>

      <div class="form-group">
        <label for="description">Описание:</label>
        <textarea
          id="description"
          v-model="description"
          minlength="10"
          maxlength="500"
          required
        ></textarea>
      </div>

      <button type="submit">Создать заказ</button>
    </form>

    <p v-if="message">{{ message }}</p>
  </main>
</template>

<script setup>
import { ref } from 'vue'

const title = ref('')
const productTypeId = ref('1')
const description = ref('')
const message = ref('')

function submitForm() {
  message.value = 'Форма заполнена. Сохранение будет реализовано позже.'
}
</script>

<style scoped>
.page {
  padding: 20px;
}

form {
  max-width: 500px;
}

.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 15px;
}

input, select, textarea {
  padding: 10px;
  margin-top: 5px;
}

textarea {
  min-height: 100px;
}

button {
  padding: 10px 20px;
  cursor: pointer;
}
</style>
