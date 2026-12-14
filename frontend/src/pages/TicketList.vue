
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

    <template v-else-if="screen === 'data'">
      <div v-if="actionError" class="error">
        {{ actionError }}
      </div>

      <TicketTable
        :items="items"
        :user-role="currentUser?.role"
        :printers="printers"
        :busy-id="busyId"
        @assign="assignOrder"
        @change-status="updateStatus"
      />
    </template>
  </main>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { currentUser } from '../api/auth.js'

import {
  getTickets,
  getPrinters,
  assignTicket,
  changeTicketStatus
} from '../api/tickets.js'

const items = ref([])
const printers = ref([])
const screen = ref('loading')
const errorMessage = ref('')
const actionError = ref('')
const busyId = ref(null)

// Загрузка заказов
async function loadTickets() {
  items.value = await getTickets()

  screen.value = items.value.length === 0
    ? 'empty'
    : 'data'
}

// Назначение исполнителя
async function assignOrder(id, assigneeUserId) {
  busyId.value = id
  actionError.value = ''

  try {
    await assignTicket(id, assigneeUserId)
    await loadTickets()
  } catch (error) {
    actionError.value = error.message
  } finally {
    busyId.value = null
  }
}

// Изменение статуса
async function updateStatus(id, status) {
  busyId.value = id
  actionError.value = ''

  try {
    await changeTicketStatus(id, status)
    await loadTickets()
  } catch (error) {
    actionError.value = error.message
  } finally {
    busyId.value = null
  }
}

// Первоначальная загрузка
onMounted(async () => {
  try {
    await loadTickets()

    if (
  ['ProductionManager', 'Printer'].includes(currentUser.value?.role)
) {
  printers.value = await getPrinters()
}
  } catch (error) {
    screen.value = 'error'

    if (error.status === 401) {
      errorMessage.value = 'Необходимо войти в систему.'
    } else if (error.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос.'
    } else {
      errorMessage.value = 'Не удалось загрузить данные. Проверьте подключение к серверу.'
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
