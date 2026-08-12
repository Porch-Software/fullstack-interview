import axios from 'axios'

const api = axios.create({
  baseURL: 'http://localhost:5000/api'
});

export function getAllClients() {
  return api.get('/clients').then(response => response.data);
}

export function getClient(id) {
  return api.get(`/clients/${id}`).then(response => response.data);
}

export function createClient(client) {
  return api.post('/clients', client).then(response => response.data);
}

export function updateClient(id, client) {
  return api.put(`/clients/${id}`, client).then(response => response.data);
}

export function archiveClient(id) {
  return api.post(`/clients/${id}/archive`).then(response => response.data);
}