import axios from 'axios'

const API_BASE_URL = 'http://localhost:5000/api/clients'

export default {
  getAllClients() {
    return axios.get(API_BASE_URL)
  },
  getClient(id) {
    return axios.get(`${API_BASE_URL}/${id}`)
  },
  createClient(client) {
    return axios.post(API_BASE_URL, client)
  },
  updateClient(id, client) {
    return axios.put(`${API_BASE_URL}/${id}`, client)
  },
  archiveClient(id) {
    return axios.put(`${API_BASE_URL}/${id}/archive`)
  }
}
