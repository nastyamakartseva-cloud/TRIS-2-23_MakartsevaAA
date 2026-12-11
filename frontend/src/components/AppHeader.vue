<template>
  <header class="app-header">
    <h1>Печать тиража</h1>

    <nav>
      <router-link to="/">Список заказов</router-link>
      <router-link to="/new">Создать заказ</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>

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
</style>
