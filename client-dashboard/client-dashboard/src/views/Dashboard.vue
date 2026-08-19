<template>
  <div class="container">
    <div class="d-flex justify-content-between align-items-center mb-5">
      <div>
        <h2 class="page-title">Client Dashboard</h2>
        <p class="text-muted">Manage your clients and their contact information</p>
      </div>
      <b-button class="btn-create shadow" @click="createNewClient">
        <b-icon icon="plus-circle" class="mr-2"></b-icon>Create New
      </b-button>
    </div>

    <b-alert v-if="error" show variant="danger" class="shadow-sm border-0">{{ error }}</b-alert>

    <div class="table-container shadow-sm">
      <b-table 
        hover 
        borderless
        :items="clients" 
        :fields="fields" 
        @row-clicked="goToClient"
        class="custom-table mb-0"
        tbody-tr-class="table-row-hover"
      >
        <template #cell(name)="data">
          <div class="d-flex align-items-center">
            <div class="avatar bg-primary text-white mr-3">
              {{ data.item.firstName.charAt(0) }}{{ data.item.lastName.charAt(0) }}
            </div>
            <div>
              <div class="font-weight-bold text-dark">{{ data.item.firstName }} {{ data.item.lastName }}</div>
              <div class="small text-muted">{{ data.item.email || 'No email provided' }}</div>
            </div>
          </div>
        </template>
        
        <template #cell(phoneNumbers)="data">
          <div v-if="data.item.phoneNumbers.length > 0">
            <b-badge variant="light" class="phone-badge text-primary" v-for="phone in data.item.phoneNumbers" :key="phone.id">
              <b-icon icon="telephone" class="mr-1"></b-icon>{{ phone.number }}
            </b-badge>
          </div>
          <span v-else class="text-muted small">No numbers</span>
        </template>

        <template #cell(actions)="data">
          <b-button variant="light" size="sm" class="btn-action text-primary rounded-pill px-3" @click.stop="goToClient(data.item)">
            Edit
          </b-button>
        </template>
      </b-table>
      
      <div v-if="clients.length === 0 && !error" class="text-center py-5 empty-state">
        <b-icon icon="inbox" font-scale="4" class="text-light mb-3"></b-icon>
        <h4 class="text-muted">No clients found</h4>
        <p class="text-muted mb-4">You haven't added any clients yet.</p>
        <b-button class="btn-create shadow-sm" @click="createNewClient">Get Started</b-button>
      </div>
    </div>
  </div>
</template>

<script>
import api from '../services/api';

export default {
  name: 'Dashboard',
  data() {
    return {
      clients: [],
      error: null,
      fields: [
        { key: 'name', label: 'Client Details' },
        { key: 'phoneNumbers', label: 'Phone Numbers' },
        { key: 'actions', label: '', class: 'text-right' }
      ]
    };
  },
  async created() {
    await this.fetchClients();
  },
  methods: {
    async fetchClients() {
      try {
        const response = await api.getAllClients();
        this.clients = response.data;
      } catch (err) {
        this.error = 'Failed to load clients. Please check the backend connection.';
      }
    },
    createNewClient() {
      this.$router.push('/client');
    },
    goToClient(item) {
      this.$router.push(`/client/${item.id}`);
    }
  }
};
</script>

<style scoped>
.page-title {
  font-weight: 700;
  color: #2c3e50;
  margin-bottom: 0.2rem;
}

.btn-create {
  background: linear-gradient(135deg, #4e54c8 0%, #8f94fb 100%);
  border: none;
  font-weight: 600;
  padding: 0.6rem 1.5rem;
  border-radius: 50px;
  transition: transform 0.2s, box-shadow 0.2s;
}

.btn-create:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 15px rgba(78, 84, 200, 0.4) !important;
}

.table-container {
  background: white;
  border-radius: 15px;
  overflow: hidden;
}

.custom-table th {
  text-transform: uppercase;
  font-size: 0.75rem;
  letter-spacing: 0.5px;
  color: #a0aec0;
  border-bottom: 1px solid #edf2f7;
  padding: 1rem 1.5rem;
}

.custom-table td {
  padding: 1rem 1.5rem;
  vertical-align: middle;
}

::v-deep .table-row-hover {
  cursor: pointer;
  transition: background-color 0.2s;
}

::v-deep .table-row-hover:hover {
  background-color: #f8faff !important;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 0.9rem;
  background: linear-gradient(135deg, #4e54c8 0%, #8f94fb 100%);
}

.phone-badge {
  font-weight: 500;
  font-size: 0.85rem;
  padding: 0.4rem 0.8rem;
  margin-right: 0.5rem;
  margin-bottom: 0.2rem;
  background-color: #edf2f7;
  border-radius: 6px;
}

.btn-action {
  font-weight: 600;
  transition: background-color 0.2s;
}

.btn-action:hover {
  background-color: #edf2f7;
}

.empty-state {
  background-color: #fcfcfc;
}

.text-light {
  color: #e2e8f0 !important;
}
</style>
