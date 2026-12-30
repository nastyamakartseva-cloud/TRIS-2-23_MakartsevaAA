<template>
  <div class="table-container">
    <h2>Список заказов на печать</h2>

    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Название заказа</th>
          <th>Вид изделия</th>
          <th>Статус</th>
          <th>Исполнитель</th>
          <th>Действия</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ productTypeName(item.productTypeId) }}</td>
          <td>{{ statusName(item.status) }}</td>

          <td>
            <template v-if="item.assigneeUserId">
              {{ printerName(item.assigneeUserId) }}
            </template>
            <template v-else>
              Не назначен
            </template>
          </td>

          <td class="actions">
            <!-- Назначение исполнителя -->
            <template v-if="userRole === 'ProductionManager'">
              <select
                v-model="selectedPrinters[item.id]"
                :disabled="busyId === item.id"
              >
                <option value="">Выберите печатника</option>

                <option
                  v-for="printer in printers"
                  :key="printer.id"
                  :value="printer.id"
                >
                  {{ printer.name }}
                </option>
              </select>

              <button
                @click="assign(item)"
                :disabled="!selectedPrinters[item.id] || busyId === item.id"
              >
                Назначить
              </button>
            </template>

            <!-- Изменение статуса -->
            <template v-else-if="userRole === 'Printer'">
              <button
                v-if="item.status === 'New' && item.assigneeUserId"
                @click="$emit('change-status', item.id, 'InProgress')"
                :disabled="busyId === item.id"
              >
                Начать выполнение
              </button>

              <button
                v-if="item.status === 'InProgress'"
                @click="$emit('change-status', item.id, 'Closed')"
                :disabled="busyId === item.id"
              >
                Завершить
              </button>

              <button
                v-if="item.status === 'New' || item.status === 'InProgress'"
                class="cancel-button"
                @click="$emit('change-status', item.id, 'Cancelled')"
                :disabled="busyId === item.id"
              >
                Отменить
              </button>
            </template>

            <span v-else>
              —
            </span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { reactive } from 'vue'

const props = defineProps({
  items: {
    type: Array,
    required: true
  },
  userRole: {
    type: String,
    default: ''
  },
  printers: {
    type: Array,
    default: () => []
  },
  busyId: {
    type: Number,
    default: null
  }
})

const emit = defineEmits(['assign', 'change-status'])

const selectedPrinters = reactive({})

// Названия видов печатных изделий
function productTypeName(id) {
  const names = {
    1: 'Рекламные буклеты',
    2: 'Визитки'
  }

  return names[id] || `Неизвестный вид (${id})`
}

// Названия статусов
function statusName(status) {
  const names = {
    New: 'Новый',
    InProgress: 'В работе',
    Closed: 'Завершён',
    Cancelled: 'Отменён'
  }

  return names[status] || status
}

// Имя исполнителя
function printerName(id) {
  const printer = props.printers.find(
    item => item.id === id
  )

  return printer ? printer.name : `ID ${id}`
}

// Назначение исполнителя
function assign(item) {
  const printerId = Number(selectedPrinters[item.id])

  if (!printerId) {
    return
  }

  emit('assign', item.id, printerId)
}
</script>

<style scoped>
.table-container {
  padding: 20px;
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

th, td {
  border: 1px solid #ddd;
  padding: 12px;
  text-align: left;
}

th {
  background-color: #2c3e50;
  color: white;
}

tr:nth-child(even) {
  background-color: #f2f2f2;
}

.actions {
  min-width: 190px;
}

select {
  display: block;
  width: 100%;
  padding: 7px;
  margin-bottom: 8px;
}

button {
  padding: 7px 10px;
  margin: 3px;
  cursor: pointer;
}

button:disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.cancel-button {
  background-color: #f5d6d6;
  border: 1px solid #c66;
}
</style>
