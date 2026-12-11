<template>
  <main class="page">
    <h2>Заказы на печать</h2>
    <p>Список заказов типографии «Принт-Сервис».</p>
    <TicketTable :items="items" />
  </main>
</template>

<script setup>
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'
</script>

<style scoped>
.page {
  padding: 20px;
}
</style>
