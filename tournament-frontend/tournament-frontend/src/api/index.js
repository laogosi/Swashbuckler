import axios from 'axios';

const api = axios.create({
  baseURL: 'https://localhost:7245/api', // твій бекенд
});

export default api;
