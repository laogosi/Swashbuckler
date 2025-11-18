<template>
  <div class="create-container">
    <h2>Створення турніру</h2>

    <form @submit.prevent="createTournament">
      <input v-model="name" type="text" placeholder="Назва турніру" required />
      <textarea v-model="description" placeholder="Опис турніру"></textarea>

      <label>Дата початку:</label>
      <input v-model="startDate" type="date" required />

      <label>Дата завершення:</label>
      <input v-model="endDate" type="date" required />

      <label>Максимальна кількість учасників:</label>
      <input v-model="maxParticipants" type="number" min="2" required />

      <button type="submit">Створити турнір</button>
    </form>
  </div>
</template>

<script setup>import { ref } from 'vue'
import axios from 'axios'
import { useRouter } from 'vue-router'

const router = useRouter()

const name = ref('')
const description = ref('')
const startDate = ref('')
const endDate = ref('')
const maxParticipants = ref(8)

const createTournament = async () => {
  try {
    const token = localStorage.getItem('jwt')
    if (!token) {
      alert('❌ Спочатку увійди як організатор!')
      router.push('/login')
      return
    }

    const response = await axios.post(
      'https://localhost:7245/api/tournaments',
      {
        name: name.value,
        description: description.value,
        startDate: startDate.value,
        endDate: endDate.value,
        maxParticipants: maxParticipants.value
      },
      {
        headers: { Authorization: `Bearer ${token}` }
      }
    )

    alert('✅ Турнір створено успішно!')
    console.log(response.data)
    router.push('/') // перекидаємо на головну
  } catch (error) {
    console.error(error)
    if (error.response?.status === 403) alert('⛔ Недостатньо прав!')
    else alert('❌ Помилка при створенні турніру')
  }
}</script>

<style scoped>
  .create-container {
    max-width: 600px;
    margin: 50px auto;
    background: #1e1e1e;
    color: white;
    padding: 30px;
    border-radius: 10px;
    box-shadow: 0 0 20px rgba(0,0,0,0.4);
  }

  h2 {
    text-align: center;
    margin-bottom: 20px;
  }

  form {
    display: flex;
    flex-direction: column;
  }

  input, textarea {
    margin-bottom: 15px;
    padding: 10px;
    border-radius: 6px;
    border: none;
  }

  textarea {
    resize: none;
    min-height: 80px;
  }

  button {
    background: #00bcd4;
    border: none;
    color: white;
    padding: 10px;
    border-radius: 6px;
    cursor: pointer;
  }

    button:hover {
      background: #0097a7;
    }
</style>
