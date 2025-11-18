<template>
  <div class="auth-container">
    <h2>Вхід</h2>
    <form @submit.prevent="login">
      <input v-model="email" type="email" placeholder="Email" required />
      <input v-model="password" type="password" placeholder="Пароль" required />
      <button type="submit">Увійти</button>
    </form>

    <p class="redirect">
      Немає акаунта?
      <router-link to="/register">Реєстрація</router-link>
    </p>
  </div>
</template>

<script setup>
  import { ref } from 'vue'
  import { useRouter } from 'vue-router'
  import axios from 'axios'
  import { jwtDecode } from 'jwt-decode'


  const email = ref('')
  const password = ref('')
  const router = useRouter()

  const login = async () => {
    try {
      const response = await axios.post('https://localhost:7245/api/auth/login', {
        email: email.value,
        password: password.value
      })

      if (response.status === 200 && response.data.token) {
        const token = response.data.token
        localStorage.setItem('jwt', token)

        // розшифруємо токен
        const decoded = jwtDecode(token)
        const email = decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"]
        const role = decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || 'participant'

        localStorage.setItem('userEmail', email)
        localStorage.setItem('userRole', role)

        alert('✅ Вхід успішний!')
        window.location.href = '/'
      }
      else {
        alert('❌ Невірний логін або пароль')
      }
    } catch (error) {
      if (error.response && error.response.status === 401) {
        alert('❌ Невірний логін або пароль')
      } else {
        console.error(error)
        alert('⚠️ Сталася помилка під час входу.')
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

  input {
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
