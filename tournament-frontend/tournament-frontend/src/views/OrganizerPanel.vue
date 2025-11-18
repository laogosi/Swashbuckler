<template>
  <div class="panel">
    <h2>Мої турніри</h2>

    <div v-if="loading">Завантаження...</div>

    <div v-else>
      <div v-for="tournament in tournaments"
           :key="tournament.id"
           class="tournament-card">
        <h3>{{ tournament.name }}</h3>
        <p><strong>Дата:</strong> {{ new Date(tournament.startDate).toLocaleDateString() }}</p>
        <p><strong>Макс. учасників:</strong> {{ tournament.maxParticipants }}</p>

        <div class="actions">
          <button @click="loadParticipants(tournament.id)">Учасники</button>
          <button @click="generateBracket(tournament.id)">Генерувати сітку</button>
          <button class="danger" @click="deleteTournament(tournament.id)">Видалити</button>
        </div>

        <!-- Список учасників -->
        <div v-if="selectedTournamentId === tournament.id" class="participants">
          <h4>Учасники:</h4>
          <ul>
            <li v-for="p in participants" :key="p.id">
              {{ p.userName || 'Невідомий користувач' }}
              <button @click="removeParticipant(tournament.id, p.id)">🗑️</button>
            </li>
          </ul>

          <!-- Додавання учасника -->
          <div class="add-participant">
            <input v-model="newUserId" placeholder="ID користувача" type="number" />
            <button @click="addParticipant(tournament.id)">Додати</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>import { ref, onMounted } from 'vue'
import axios from 'axios'

const tournaments = ref([])
const participants = ref([])
const selectedTournamentId = ref(null)
const loading = ref(true)
const newUserId = ref('')

const deleteTournament = async (tournamentId) => {
  if (!confirm('Точно видалити турнір? Це незворотно.')) return

  try {
    await axios.delete(`https://localhost:7245/api/tournaments/${tournamentId}`, {
      headers: { Authorization: `Bearer ${localStorage.getItem('jwt')}` }
    })
    alert('Турнір видалено!')
    loadTournaments()
  } catch (err) {
    alert('Помилка при видаленні турніру')
    console.error(err)
  }
}


const loadTournaments = async () => {
  try {
    const token = localStorage.getItem('jwt')
    const res = await axios.get('https://localhost:7245/api/tournaments/my', {
      headers: { Authorization: `Bearer ${token}` },
    })
    tournaments.value = res.data
  } catch (err) {
    console.error('Помилка при завантаженні турнірів:', err)
  } finally {
    loading.value = false
  }
}

const loadParticipants = async (tournamentId) => {
  selectedTournamentId.value =
    selectedTournamentId.value === tournamentId ? null : tournamentId

  if (selectedTournamentId.value) {
    const res = await axios.get(`https://localhost:7245/api/tournaments/${tournamentId}`, {
      headers: { Authorization: `Bearer ${localStorage.getItem('jwt')}` },
    })
    participants.value = res.data.participants || []
  }
}

const addParticipant = async (tournamentId) => {
  if (!newUserId.value) return alert('Введіть ID користувача')

  try {
    await axios.post(
      `https://localhost:7245/api/tournaments/${tournamentId}/participants`,
      { userId: parseInt(newUserId.value) },
      { headers: { Authorization: `Bearer ${localStorage.getItem('jwt')}` } }
    )
    alert('Учасника додано!')
    loadParticipants(tournamentId)
    newUserId.value = ''
  } catch (err) {
    alert('Помилка при додаванні учасника')
    console.error(err)
  }
}

const removeParticipant = async (tournamentId, participantId) => {
  if (!confirm('Видалити цього учасника?')) return
  try {
    await axios.delete(
      `https://localhost:7245/api/tournaments/${tournamentId}/participants/${participantId}`,
      { headers: { Authorization: `Bearer ${localStorage.getItem('jwt')}` } }
    )
    alert('Учасника видалено!')
    loadParticipants(tournamentId)
  } catch (err) {
    alert('Помилка при видаленні учасника')
    console.error(err)
  }
}

const generateBracket = async (tournamentId) => {
  try {
    await axios.post(
      `https://localhost:7245/api/tournaments/${tournamentId}/generate-bracket`,
      {},
      { headers: { Authorization: `Bearer ${localStorage.getItem('jwt')}` } }
    )
    alert('Сітку згенеровано!')
  } catch (err) {
    alert('Помилка при генерації сітки')
    console.error(err)
  }
}

onMounted(() => loadTournaments())</script>

<style scoped>
  .actions .danger {
    background: #d9534f;
  }

    .actions .danger:hover {
      background: #c9302c;
    }

  .panel {
    max-width: 800px;
    margin: 40px auto;
    padding: 20px;
    background: #1e1e1e;
    color: white;
    border-radius: 10px;
    box-shadow: 0 0 10px rgba(0,0,0,0.3);
  }

  .tournament-card {
    background: #2a2a2a;
    padding: 15px;
    margin-bottom: 15px;
    border-radius: 8px;
  }

  .actions button {
    background: #00bcd4;
    border: none;
    color: white;
    padding: 6px 10px;
    border-radius: 6px;
    margin-right: 8px;
    cursor: pointer;
  }

    .actions button:hover {
      background: #0097a7;
    }

  .participants {
    margin-top: 10px;
    padding: 10px;
    background: #333;
    border-radius: 6px;
  }

  .add-participant {
    display: flex;
    margin-top: 10px;
    gap: 8px;
  }

    .add-participant input {
      flex: 1;
      padding: 5px;
    }

    .add-participant button {
      background: #28a745;
      color: white;
      border: none;
      padding: 6px 10px;
      border-radius: 6px;
    }

      .add-participant button:hover {
        background: #218838;
      }
</style>
