<template>
  <div id="app">
    <nav class="navbar p-shadow-4">
      <div class="navbar-content">
        <h1 class="navbar-title">Plumsail Forms</h1>
        <div class="nav-links">
          <router-link to="/" class="nav-link">
            <i class="pi pi-plus"></i> New Submission
          </router-link>
          <router-link to="/submissions" class="nav-link">
            <i class="pi pi-list"></i> All Submissions
          </router-link>
        </div>
      </div>
    </nav>
    
    <main class="main-content">
      <router-view />
    </main>

    <Dialog 
      v-model:visible="showSuccessDialog" 
      modal 
      header="Success!" 
      :style="{ width: '400px' }"
    >
      <p>Submission sent successfully!</p>
      <template #footer>
        <Button label="OK" @click="showSuccessDialog = false" />
      </template>
    </Dialog>
  </div>
</template>

<script>
import { ref, provide, onMounted } from 'vue';

export default {
  name: 'App',
  setup() {
    const showSuccessDialog = ref(false);
    
    const showSuccessMessage = () => {
      showSuccessDialog.value = true;
    };

    onMounted(async () => {
      try {
        const api = await import('./services/api');
        console.log('API service loaded successfully');
      } catch (error) {
        console.error('Failed to load API service:', error);
      }
    });

    provide('showSuccess', showSuccessMessage);

    return {
      showSuccessDialog
    };
  }
}
</script>

<style>
/* Базовые стили */
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

#app {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.navbar {
  background: rgba(255, 255, 255, 0.95);
  backdrop-filter: blur(10px);
  padding: 1rem 0;
  position: sticky;
  top: 0;
  z-index: 1000;
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);
}

.navbar-content {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 2rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.navbar-title {
  color: #2c3e50;
  font-size: 1.5rem;
  font-weight: 600;
}

.nav-links {
  display: flex;
  gap: 1rem;
}

.nav-link {
  color: #2c3e50 !important;
  text-decoration: none;
  padding: 0.75rem 1.5rem;
  border-radius: 8px;
  transition: all 0.3s ease;
  font-weight: 500;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.nav-link:hover {
  background: #3498db;
  color: white !important;
  transform: translateY(-2px);
}

.nav-link.router-link-active {
  background: #2c3e50;
  color: white !important;
}

.main-content {
  padding: 2rem;
  max-width: 1200px;
  margin: 0 auto;
  min-height: calc(100vh - 80px);
}

/* ВАЖНО: Переопределение стилей для всех компонентов PrimeVue */
.p-component {
  color: #2c3e50 !important;
}

/* Стили для всех input элементов */
.p-inputtext,
.p-textarea,
.p-dropdown,
.p-calendar,
.p-multiselect {
  background: #ffffff !important;
  color: #2c3e50 !important;
  border: 1px solid #ced4da !important;
}

.p-inputtext:focus,
.p-textarea:focus,
.p-dropdown:focus,
.p-calendar:focus,
.p-multiselect:focus {
  box-shadow: 0 0 0 2px rgba(108, 117, 125, 0.2) !important;
  border-color: #6c757d !important;
  outline: none !important;
}

/* Стили для выпадающих списков */
.p-dropdown-panel,
.p-multiselect-panel {
  background: #ffffff !important;
  color: #2c3e50 !important;
  border: 1px solid #ced4da !important;
}

.p-dropdown-item,
.p-multiselect-item {
  background: #ffffff !important;
  color: #2c3e50 !important;
}

.p-dropdown-item:hover,
.p-multiselect-item:hover {
  background: #f8f9fa !important;
  color: #2c3e50 !important;
}

.p-dropdown-item.p-highlight,
.p-multiselect-item.p-highlight {
  background: #6c757d !important;
  color: #ffffff !important;
}

/* Таблицы */
.p-datatable {
  background: white !important;
  color: #2c3e50 !important;
}

.p-datatable .p-datatable-thead > tr > th {
  background: #f8f9fa !important;
  color: #2c3e50 !important;
  border-color: #dee2e6 !important;
}

.p-datatable .p-datatable-tbody > tr {
  background: white !important;
  color: #2c3e50 !important;
}

.p-datatable .p-datatable-tbody > tr > td {
  background: white !important;
  color: #2c3e50 !important;
  border-color: #dee2e6 !important;
}

.p-datatable .p-datatable-tbody > tr:hover > td {
  background: #f8f9fa !important;
  color: #2c3e50 !important;
}

/* Диалоги */
.p-dialog {
  background: white !important;
  color: #2c3e50 !important;
}

.p-dialog .p-dialog-header {
  background: white !important;
  color: #2c3e50 !important;
  border-bottom: 1px solid #dee2e6 !important;
}

.p-dialog .p-dialog-content {
  background: white !important;
  color: #2c3e50 !important;
}

.p-dialog .p-dialog-footer {
  background: white !important;
  border-top: 1px solid #dee2e6 !important;
}

/* Кнопки */
.p-button {
  color: #ffffff !important;
}

.p-button.p-button-secondary {
  background: #6c757d !important;
  border-color: #6c757d !important;
}

/* Чекбоксы */
.p-checkbox .p-checkbox-box {
  background: #ffffff !important;
  border: 1px solid #ced4da !important;
  color: #2c3e50 !important;
}

.p-checkbox .p-checkbox-box.p-highlight {
  background: #6c757d !important;
  border-color: #6c757d !important;
}

/* Радио кнопки */
.p-radiobutton .p-radiobutton-box {
  background: #ffffff !important;
  border: 1px solid #ced4da !important;
}

.p-radiobutton .p-radiobutton-box.p-highlight {
  background: #6c757d !important;
  border-color: #6c757d !important;
}

/* Сообщения */
.p-message {
  background: white !important;
  color: #2c3e50 !important;
  border: 1px solid #dee2e6 !important;
}

.p-message.p-message-success {
  background: #d4edda !important;
  color: #155724 !important;
  border-color: #c3e6cb !important;
}

/* Карточки */
.p-card {
  background: white !important;
  color: #2c3e50 !important;
}

.p-card .p-card-body {
  background: white !important;
  color: #2c3e50 !important;
}

.p-card .p-card-title {
  color: #2c3e50 !important;
}

.p-card .p-card-content {
  color: #2c3e50 !important;
}
</style>