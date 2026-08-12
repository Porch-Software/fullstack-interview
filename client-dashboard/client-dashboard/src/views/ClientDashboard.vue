<template>
  <div class="page">
    <header class="page-header">
      <div class="page-header-start">
        <h1 :class="{ 'hide-on-mobile': !showCreateForm }">
          {{ showCreateForm ? 'Create Client' : 'Client Dashboard' }}
        </h1>
        <button
          v-if="showCreateForm"
          type="button"
          class="linkish"
          @click="showCreateForm = false"
        >
          Back to dashboard
        </button>
      </div>

      <div v-if="showCreateForm" class="actions">
        <button type="submit" form="client-create-form" class="btn-save">
          Save
        </button>
      </div>
      <button
        v-else
        type="button"
        class="btn-primary"
        @click="showCreateForm = true"
      >
        Create New
      </button>
    </header>

    <p v-if="loading">Loading clients...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <ClientCreateForm
      v-if="showCreateForm"
      @submit="handleCreate"
    />

    <div v-else-if="!loading && !error" class="dashboard-list">
      <div class="search-bar">
        <label for="client-search" class="field-label">Search</label>
        <input
          id="client-search"
          v-model="searchQuery"
          type="search"
          placeholder="Filter by name, email, or phone..."
        />
      </div>

      <ul class="client-list">
        <li
          v-for="client in filteredClients"
          :key="client.id"
          class="client-row"
          @click="goToClient(client.id)"
        >
          <span class="client-name">
            {{ client.firstName }} {{ client.lastName }}
          </span>
          <span class="client-email">
            {{ client.email || '—' }}
          </span>
          <ul class="client-phones">
            <li
              v-for="(phone, index) in visiblePhones(client)"
              :key="index"
            >
              {{ phone }}
            </li>
            <li
              v-if="phoneOverflowCount(client) > 0"
              class="client-phones-more"
            >
              ... ({{ phoneOverflowCount(client) }} more)
            </li>
            <li v-if="!client.phoneNumbers || !client.phoneNumbers.length">
              —
            </li>
          </ul>
        </li>
        <li v-if="clients.length === 0" class="empty">
          No clients yet. Click Create New to add one.
        </li>
        <li v-else-if="filteredClients.length === 0" class="empty">
          No clients match your search.
        </li>
      </ul>
    </div>
  </div>
</template>

<script>
import ClientCreateForm from '../components/ClientCreateForm.vue'
import { getAllClients, createClient } from '../api/clients'

export default {
  name: 'ClientDashboard',
  components: { ClientCreateForm },
  data() {
    return {
      clients: [],
      loading: false,
      error: null,
      showCreateForm: false,
      searchQuery: ''
    }
  },
  computed: {
    filteredClients() {
      const query = this.searchQuery.trim().toLowerCase()
      if (!query) {
        return this.clients
      }

      return this.clients.filter(client => this.matchesSearch(client, query))
    }
  },
  created() {
    this.loadClients()
  },
  methods: {
    matchesSearch(client, query) {
      const name = `${client.firstName || ''} ${client.lastName || ''}`.toLowerCase()
      const email = (client.email || '').toLowerCase()
      const phones = (client.phoneNumbers || []).join(' ').toLowerCase()

      return name.includes(query)
        || email.includes(query)
        || phones.includes(query)
    },
    async loadClients() {
      this.loading = true
      this.error = null
      try {
        this.clients = await getAllClients()
      } catch (err) {
        this.error = 'Failed to load clients.'
      } finally {
        this.loading = false
      }
    },
    async handleCreate(payload) {
      try {
        await createClient(payload)
        this.showCreateForm = false
        await this.loadClients()
      } catch (err) {
        this.error = 'Failed to create client.'
      }
    },
    goToClient(id) {
      this.$router.push({ name: 'ClientManagement', params: { id } })
    },
    visiblePhones(client) {
      const phones = client.phoneNumbers || []
      return phones.slice(0, 3)
    },
    phoneOverflowCount(client) {
      const phones = client.phoneNumbers || []
      return Math.max(0, phones.length - 3)
    }
  }
}
</script>

<style lang="scss" scoped>
.search-bar {
  margin-bottom: 1rem;
  text-align: left;

  input {
    width: 100%;
    box-sizing: border-box;
  }
}

.client-list {
  list-style: none;
  padding: 0;
  margin: 0;
  background: var(--color-surface);
  border: 1px solid var(--color-border-soft);
  border-radius: 6px;
  overflow: hidden;
}

.client-row {
  display: grid;
  grid-template-columns: minmax(0, 1.2fr) minmax(0, 1fr) minmax(0, 1fr);
  gap: 1rem;
  align-items: start;
  padding: 0.85rem 1rem;
  border-bottom: 1px solid var(--color-border-soft);
  cursor: pointer;
  transition: background 0.12s ease;

  &:last-child {
    border-bottom: none;
  }

  &:hover {
    background: var(--color-primary-soft);
  }
}

.client-name {
  font-weight: 600;
}

.client-email {
  color: var(--color-muted);
  font-size: 0.95rem;
}

.client-phones {
  list-style: none;
  margin: 0;
  padding: 0;
  color: var(--color-muted);
  font-size: 0.95rem;
  text-align: right;

  li {
    display: block;
    line-height: 1.35;
  }
}

.client-phones-more {
  font-style: italic;
}

@media (max-width: 767px) {
  .client-row {
    grid-template-columns: 1fr;
    gap: 0.35rem;
  }

  .client-phones {
    text-align: left;
  }
}

.empty {
  padding: 1rem;
  color: var(--color-muted);
  cursor: default;

  &:hover {
    background: transparent;
  }
}
</style>
