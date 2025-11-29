import axios from 'axios';

// Бэкенд работает на порту 5138 (из вашего лога)
const API_BASE_URL = 'http://localhost:5138/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 10000, // 10 секунд таймаут
});

// Обработка ошибок
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    console.error('API Error:', error.response?.data || error.message);
    return Promise.reject(error);
  }
);

export const submissionsApi = {
  // Создать новую заявку
  async create(submission) {
    const response = await apiClient.post('/submissions', submission);
    return response.data;
  },
  
  // Получить все заявки
  async getAll() {
    const response = await apiClient.get('/submissions');
    return response.data;
  },
  
  // Поиск заявок
  async search(searchCriteria) {
    const response = await apiClient.post('/submissions/search', searchCriteria);
    return response.data;
  }
};

export default apiClient;