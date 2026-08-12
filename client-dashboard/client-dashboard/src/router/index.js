import Vue from 'vue'
import VueRouter from 'vue-router'
import ClientDashboard from '../views/ClientDashboard.vue'

Vue.use(VueRouter)

const routes = [
  {
    path: '/',
    name: 'ClientDashboard',
    component: ClientDashboard
  },
  {
    path: '/clients/:id',
    name: 'ClientManagement',
    component: () => import('../views/ClientManagement.vue'),
    props: true
  }
];

const router = new VueRouter({
  mode: 'history',
  base: process.env.BASE_URL,
  routes
});

export default router;
