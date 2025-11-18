import { createRouter, createWebHistory } from 'vue-router'
import TournamentsView from '../views/TournamentsView.vue'
import RegisterView from '../views/RegisterView.vue'
import LoginView from '../views/LoginView.vue'
import CreateTournamentView from '../views/CreateTournamentView.vue'
import TournamentBracketView from '../views/TournamentBracketView.vue'
import OrganizerPanel from '../views/OrganizerPanel.vue'

const HelpView = {
  template: '<div style="text-align:center; margin-top:50px;"><h2>Допомога</h2><p>Тут буде FAQ або інструкції.</p></div>'
}

const routes = [
  { path: '/', name: 'tournaments', component: TournamentsView },
  { path: '/help', name: 'help', component: HelpView },
  { path: '/register', name: 'register', component: RegisterView },
  { path: '/login', name: 'login', component: LoginView },
  { path: '/create-tournament', name: 'create-tournament', component: CreateTournamentView },
  { path: '/organizer-panel', name: 'organizer-panel', component: OrganizerPanel },
  { path: '/tournament/:id', name: 'tournament', component: TournamentBracketView }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
