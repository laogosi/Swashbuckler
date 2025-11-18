<template>
  <div class="tournaments">
    <h1>Список турнірів</h1>
    <div v-if="tournaments.length">
      <div v-for="t in tournaments"
           :key="t.id"
           class="tournament-card"
           @click="openBracket(t.id)">
        <h3>{{ t.name }}</h3>
        <p>{{ t.description }}</p>
        <small>{{ new Date(t.startDate).toLocaleDateString() }}</small>
      </div>
    </div>
    <p v-else>Турнірів ще немає</p>
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue'
  import axios from '../api'
  import { useRouter } from 'vue-router'

  const router = useRouter()
  const tournaments = ref([])

  const openBracket = (id) => {
    router.push(`/tournament/${id}`)
  }

  onMounted(async () => {
    const res = await axios.get('/tournaments')
    tournaments.value = res.data
  })
</script>

<style scoped>
  .tournament-card {
    background: #2a2a2a;
    color: #fff;
    border-radius: 8px;
    padding: 10px 16px;
    margin: 10px;
    cursor: pointer;
    transition: all 0.2s ease;
  }

    .tournament-card:hover {
      background: #00bcd4;
    }
</style>
