<template>
  <div class="dashboard">
    <div class="dashboard-header">
      <h1>Client Dashboard</h1>
      <button class="btn btn-primary" @click="toggleCreateForm">
        {{ showCreateForm ? 'Cancel' : 'Create New' }}
      </button>
    </div>

    <div v-if="showCreateForm" class="create-form">
      <h2>New Client</h2>
      <div class="form-row">
        <input v-model="newClient.firstName" placeholder="First Name" />
        <input v-model="newClient.lastName" placeholder="Last Name" />
        <input v-model="newClient.middleName" placeholder="Middle Name (optional)" />
      </div>
      <div class="form-row">
        <input v-model="newClient.contactEmail" placeholder="Email" />
      </div>

      <h3>Photo</h3>
      <div class="image-picker">
        <img
          v-for="option in imageOptions"
          :key="option.key"
          :src="option.src"
          :alt="option.label"
          :title="option.label"
          class="image-option"
          :class="{ selected: newClient.imageOption === option.key }"
          @click="newClient.imageOption = option.key"
        />
      </div>

      <h3>Phone Numbers</h3>
      <div v-for="(phone, index) in newClient.phoneNumbers" :key="index" class="form-row">
        <input v-model="phone.phoneNumber" placeholder="Phone Number" />
        <input v-model="phone.phoneType" placeholder="Type (Mobile, Home, Work)" />
        <button class="btn btn-danger" @click="newClient.phoneNumbers.splice(index, 1)">Remove</button>
      </div>
      <button class="btn" @click="addPhoneNumber(newClient)">+ Add Phone Number</button>

      <div class="form-actions">
        <button class="btn btn-primary" @click="submitCreate">Save Client</button>
      </div>
    </div>

    <div v-if="loading">Loading clients...</div>
    <div v-else-if="error" class="error">{{ error }}</div>
    <table v-else class="client-table">
      <thead>
        <tr>
          <th>Photo</th>
          <th>Name</th>
          <th>Email</th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="client in unarchivedClients"
          :key="client.clientID"
          class="client-row"
          @click="goToClient(client.clientID)"
        >
          <td>
            <img
              v-if="resolveClientImage(client.imageOption)"
              :src="resolveClientImage(client.imageOption)"
              class="thumbnail"
            />
          </td>
          <td>{{ client.firstName }} {{ client.lastName }}</td>
          <td>{{ client.contactEmail }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import clientService from '../services/clientService'
import { clientImageOptions, resolveClientImage } from '../assets/clients'

export default {
  name: 'ClientDashboard',
  data() {
    return {
      clients: [],
      loading: true,
      error: null,
      showCreateForm: false,
      newClient: this.emptyClient(),
      imageOptions: clientImageOptions
    }
  },
  computed: {
    unarchivedClients() {
      return this.clients.filter(c => !c.isArchived)
    }
  },
  created() {
    this.fetchClients()
  },
  methods: {
    resolveClientImage,
    emptyClient() {
      return {
        firstName: '',
        lastName: '',
        middleName: '',
        contactEmail: '',
        imageOption: null,
        phoneNumbers: []
      }
    },
    addPhoneNumber(client) {
      client.phoneNumbers.push({ phoneNumber: '', phoneType: '' })
    },
    async fetchClients() {
      this.loading = true
      this.error = null
      try {
        const response = await clientService.getAllClients()
        this.clients = response.data
      } catch (err) {
        this.error = 'Failed to load clients.'
      } finally {
        this.loading = false
      }
    },
    toggleCreateForm() {
      this.showCreateForm = !this.showCreateForm
      this.newClient = this.emptyClient()
    },
    async submitCreate() {
      try {
        await clientService.createClient(this.newClient)
        this.showCreateForm = false
        this.newClient = this.emptyClient()
        await this.fetchClients()
      } catch (err) {
        this.error = 'Failed to create client.'
      }
    },
    goToClient(id) {
      this.$router.push({ name: 'ClientManagement', params: { id } })
    }
  }
}
</script>

<style scoped>
.dashboard {
  max-width: 800px;
  margin: 0 auto;
  padding: 20px;
  text-align: left;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.client-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.client-table th,
.client-table td {
  padding: 10px;
  border-bottom: 1px solid #ddd;
  text-align: left;
}

.client-row {
  cursor: pointer;
}

.client-row:hover {
  background-color: #f5f5f5;
}

.create-form {
  border: 1px solid #ddd;
  border-radius: 4px;
  padding: 16px;
  margin: 16px 0;
}

.form-row {
  display: flex;
  gap: 8px;
  margin-bottom: 8px;
}

.form-row input {
  flex: 1;
  padding: 6px;
}

.form-actions {
  margin-top: 12px;
}

.image-picker {
  display: flex;
  gap: 10px;
  margin: 8px 0 16px;
}

.image-option {
  width: 70px;
  height: 70px;
  object-fit: cover;
  border-radius: 4px;
  border: 3px solid transparent;
  cursor: pointer;
  opacity: 0.6;
}

.image-option:hover {
  opacity: 0.85;
}

.image-option.selected {
  border-color: #42b983;
  opacity: 1;
}

.thumbnail {
  width: 40px;
  height: 40px;
  object-fit: cover;
  border-radius: 4px;
  display: block;
}

.btn {
  padding: 8px 14px;
  border: 1px solid #ccc;
  background: #fff;
  border-radius: 4px;
  cursor: pointer;
}

.btn-primary {
  background: #42b983;
  color: white;
  border-color: #42b983;
}

.btn-danger {
  background: #e74c3c;
  color: white;
  border-color: #e74c3c;
}

.error {
  color: #e74c3c;
}
</style>
