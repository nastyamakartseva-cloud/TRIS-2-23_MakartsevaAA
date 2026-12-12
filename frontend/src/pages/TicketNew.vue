<template>
  <main class="page">
    <h2>Создание заказа</h2>

    <form @submit.prevent="onCreate">
      <div class="form-group">
        <label for="title">Название заказа:</label>
        <input id="title" v-model="form.title" type="text" />
        <p v-if="errors.title" class="error">
          {{ errors.title }}
        </p>
      </div>

      <div class="form-group">
        <label for="productTypeId">Вид печатного изделия:</label>
        <select id="productTypeId" v-model.number="form.productTypeId">
          <option :value="1">Буклеты</option>
          <option :value="2">Визитки</option>
        </select>
        <p v-if="errors.productTypeId" class="error">
          {{ errors.productTypeId }}
        </p>
      </div>

      <div class="form-group">
        <label for="description">Описание:</label>
        <textarea id="description" v-model="form.description"></textarea>
        <p v-if="errors.description" class="error">
          {{ errors.description }}
        </p>
      </div>

      <label class="test-option">
        <input v-model="force500" type="checkbox" />
        Проверить ошибку сервера 500 (тест)
      </label>

      <p v-if="errorMessage" class="error">
        {{ errorMessage }}
      </p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать заказ' }}
      </button>
    </form>
  </main>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'

const router = useRouter()

const form = ref({
  title: '',
  productTypeId: 1,
  description: ''
})

const errors = ref({
  title: '',
  productTypeId: '',
  description: ''
})

const isSubmitting = ref(false)
const errorMessage = ref('')
const force500 = ref(false)

async function onCreate() {
  if (isSubmitting.value) return

  errors.value.title = ''
  errors.value.productTypeId = ''
  errors.value.description = ''
  errorMessage.value = ''

  const title = form.value.title.trim()
  const description = form.value.description.trim()

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Название должно содержать от 5 до 80 символов.'
  }

  if (
    !Number.isInteger(form.value.productTypeId) ||
    form.value.productTypeId <= 0
  ) {
    errors.value.productTypeId = 'Выберите корректный вид изделия.'
  }

  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание должно содержать от 10 до 500 символов.'
  }

  if (
    errors.value.title ||
    errors.value.productTypeId ||
    errors.value.description
  ) {
    return
  }

  isSubmitting.value = true

  try {
    await createTicket({
      title,
      productTypeId: form.value.productTypeId,
      description,
      force500: force500.value
    })

    router.push('/')
  } catch (error) {
    if (error.status === 400) {
      errorMessage.value = 'Проверьте поля.'
    } else if (error.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос.'
    } else {
      errorMessage.value = 'Нет связи с сервером.'
    }
  } finally {
    isSubmitting.value = false
  }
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

input,
select,
textarea {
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

button:disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.error {
  color: red;
  margin-top: 5px;
}

.test-option {
  display: block;
  margin: 15px 0;
}
</style>
