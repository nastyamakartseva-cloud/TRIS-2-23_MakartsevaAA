<template>
  <main class="page">
    <h2>Заказы на печать</h2>
    <p>Список заказов типографии «Принт-Сервис».</p>

    <p v-if="screen === 'loading'">
      Загрузка…
    </p>

    <p v-else-if="screen === 'empty'">
      Записей пока нет.
    </p>

    <div v-else-if="screen === 'error'" class="error">
      {{ errorMessage }}
    </div>

    <TicketTable
      v-else-if="screen === 'data'"
      :items="items"
    />
  </main>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { getTickets } from '../api/tickets.js'

const items = ref([])
const screen = ref('loading')
const errorMessage = ref('')

onMounted(async () => {
  try {
    items.value = await getTickets()

    if (items.value.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (error) {
    screen.value = 'error'

    if (error.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос.'
    } else {
      errorMessage.value = 'Нет связи с сервером.'
    }
  }
})
</script>

<style scoped>
.page {
  padding: 20px;
}

.error {
  color: red;
  margin-top: 15px;
}
</style>
