<template>
  <nav class="navbar">
    <div class="navbar-left">
      <router-link to="/" class="logo">Swashbuckler</router-link>
      <router-link to="/" class="nav-link">Усі турніри</router-link>
      <router-link to="/help" class="nav-link">Допомога</router-link>

      <!-- 🔹 кнопка для всіх звичайних користувачів -->
      <button v-if="isLoggedIn && userRole !== 'organizer' && userRole !== 'admin'"
              class="btn register-btn"
              @click="goToTournamentRegistration">
        Зареєструватися на турнір
      </button>
    </div>

    <div class="navbar-right">
      <div v-if="!isLoggedIn" class="auth-buttons">
        <router-link to="/register" class="btn">Реєстрація</router-link>
        <router-link to="/login" class="btn">Вхід</router-link>
      </div>

      <div v-else class="profile-menu">
        <button class="burger" @click="toggleMenu">
          ☰ {{ userEmail || 'Профіль' }}
        </button>

        <div v-if="menuOpen" class="dropdown">
          <p><strong>{{ userEmail }}</strong></p>
          <p class="user-role">Роль: {{ formatRole(userRole) }}</p>

          <!-- 🔹 організатор бачить "Створити турнір" -->
          <router-link v-if="userRole === 'organizer'"
                       to="/create-tournament"
                       class="dropdown-link">
            Створити турнір
          </router-link>

          <router-link v-if="userRole === 'organizer' || userRole === 'admin'"
                       to="/organizer-panel"
                       class="dropdown-link">Панель керування</router-link>

          <button @click="logout" class="logout-btn">Вийти</button>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup>
  import { ref, onMounted } from 'vue'
  import { useRouter } from 'vue-router'
  import axios from "axios";
  import { jwtDecode } from 'jwt-decode'

  const router = useRouter()
  const isLoggedIn = ref(false)
  const userEmail = ref('')
  const userRole = ref('')
  const menuOpen = ref(false)

  const toggleMenu = () => (menuOpen.value = !menuOpen.value)

  const logout = () => {
    localStorage.clear()
    isLoggedIn.value = false
    router.push('/')
  }

  const goToTournamentRegistration = () => {
    router.push('/tournaments')
  }

  onMounted(() => {
    const token = localStorage.getItem('jwt')
    const email = localStorage.getItem('userEmail')
    const role = localStorage.getItem('userRole')

    if (token && email) {
      isLoggedIn.value = true
      userEmail.value = email
      userRole.value = role?.toLowerCase() || ''
    }
  })

  const formatRole = (role) => {
    switch (role) {
      case 'admin':
        return 'Адміністратор'
      case 'organizer':
        return 'Організатор'
      case 'participant':
      case 'user':
        return 'Учасник'
      default:
        return 'Невідома роль'
    }
  }

</script>

<style scoped>
  /* залишаємо все старе */
  .register-btn {
    background: #3ca145;
    margin-left: 10px;
  }

    .register-btn:hover {
      background: #2c7a32;
    }

  .navbar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 12px 40px;
    background: #1e1e1e;
    color: #fff;
    box-shadow: 0 0 10px rgba(0,0,0,0.3);
  }

  .logo {
    font-weight: bold;
    color: #00bcd4;
    text-decoration: none;
    font-size: 20px;
    margin-right: 20px;
  }

  .navbar-left {
    display: flex;
    align-items: center;
    gap: 12px;
  }

  .nav-link {
    margin-right: 20px;
    text-decoration: none;
    color: white;
  }

    .nav-link:hover {
      color: #00bcd4;
    }

  .btn {
    background: #00bcd4;
    border: none;
    color: white;
    padding: 6px 14px;
    border-radius: 5px;
    text-decoration: none;
    margin-left: 10px;
  }

    .btn:hover {
      background: #0097a7;
    }

  /* 🔹 Нова кнопка для користувача */
  .register-btn {
    background: #3ca145;
  }

    .register-btn:hover {
      background: #2c7a32;
    }

  .profile-menu {
    position: relative;
  }

  .burger {
    background: transparent;
    border: 1px solid #00bcd4;
    color: white;
    padding: 6px 10px;
    border-radius: 6px;
    cursor: pointer;
  }

  .dropdown {
    position: absolute;
    right: 0;
    top: 40px;
    background: #2a2a2a;
    padding: 10px;
    border-radius: 8px;
    width: 180px;
    display: flex;
    flex-direction: column;
    gap: 8px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.4);
    z-index: 100;
  }

  .dropdown-link {
    color: white;
    text-decoration: none;
    padding: 5px 0;
  }

    .dropdown-link:hover {
      color: #00bcd4;
    }

  .logout-btn {
    background: #d9534f;
    color: white;
    border: none;
    padding: 6px;
    border-radius: 5px;
    cursor: pointer;
  }

    .logout-btn:hover {
      background: #b52b27;
    }
</style>
