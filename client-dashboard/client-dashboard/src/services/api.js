import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

export default {
  getAllClients() {
    return api.get('/client');
  },
  getClient(id) {
    return api.get(`/client/${id}`);
  },
  createClient(clientData) {
    return api.post('/client', clientData);
  },
  updateClient(id, clientData) {
    return api.put(`/client/${id}`, clientData);
  },
  archiveClient(id) {
    return api.patch(`/client/${id}/archive`);
  }
};
