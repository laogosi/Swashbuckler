<template>
  <div class="auth-container">
    <h2>Реєстрація</h2>
    <form @submit.prevent="register">
      <input v-model="email" type="email" placeholder="Email" required />
      <input v-model="password" type="password" placeholder="Пароль" required />
      <select v-model="role">
        <option value="participant">Учасник</option>
        <option value="organizer">Організатор</option>
      </select>
      <button type="submit">Зареєструватися</button>
    </form>

    <p class="redirect">
      Вже маєш акаунт?
      <router-link to="/login">Увійти</router-link>
    </p>
  </div>
</template>

<script setup>
  import { ref } from 'vue'
  import axios from 'axios'
  import { useRouter } from 'vue-router'
  import { jwtDecode } from 'jwt-decode'

  const email = ref('')
  const password = ref('')
  const role = ref('participant')
  const router = useRouter()

  const register = async () => {
    try {
      const response = await axios.post('https://localhost:7245/api/auth/register', {
        email: email.value,
        password: password.value,
        role: role.value
      })
      if (response.status === 200) {
        alert('✅ Реєстрація успішна! Тепер увійдіть.')
        window.location.href = '/'
      } else {
        alert('⚠️ Не вдалося зареєструватися')
      }
    } catch (error) {
      if (error.response && error.response.status === 400) {
        alert('❌ Користувач із такою поштою вже існує!')
      } else {
        console.error(error)
        alert('⚠️ Сталася помилка під час реєстрації.')
      }
    }
  }
</script>


<style scoped>
  .auth-container {
    max-width: 400px;
    margin: 60px auto;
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

  input, select {
    margin-bottom: 15px;
    padding: 10px;
    border-radius: 6px;
    border: none;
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

  .redirect {
    text-align: center;
    margin-top: 15px;
  }
</style>
