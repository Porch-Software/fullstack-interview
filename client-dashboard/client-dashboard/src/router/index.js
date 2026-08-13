import Vue from 'vue'
import VueRouter from 'vue-router'
import ClientDashboard from '../views/ClientDashboard.vue'
import ClientManagement from '../views/ClientManagement.vue'

Vue.use(VueRouter)

const routes = [
  {
    path: '/',
    name: 'Dashboard',
    component: ClientDashboard
  },
  {
    path: '/clients/:id',
    name: 'ClientManagement',
    component: ClientManagement
  }
]

const router = new VueRouter({
  mode: 'history',
  base: process.env.BASE_URL,
  routes
})

export default router
