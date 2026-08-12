<template>
  <div class="page">
    <header class="page-header">
      <div class="page-header-start">
        <h1>Client Management</h1>
        <button type="button" class="linkish" @click="goToDashboard">
          Back to dashboard
        </button>
      </div>

      <div v-if="!loading && !error" class="actions">
        <button
          type="submit"
          form="client-edit-form"
          class="btn-save"
          :disabled="saving || archiving"
        >
          {{ saving ? 'Saving...' : 'Save' }}
        </button>
        <button
          type="button"
          class="btn-archive"
          :disabled="saving || archiving"
          @click="handleArchive"
        >
          {{ archiving ? 'Archiving...' : 'Archive' }}
        </button>
      </div>
    </header>

    <p v-if="loading">Loading client...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <form
      v-else
      id="client-edit-form"
      class="client-form"
      @submit.prevent="handleSave"
    >
      <div>
        <label for="firstName">First name</label>
        <input id="firstName" v-model.trim="firstName" required />
      </div>

      <div>
        <label for="lastName">Last name</label>
        <input id="lastName" v-model.trim="lastName" required />
      </div>

      <div>
        <label for="email">Email</label>
        <input id="email" v-model.trim="email" type="email" />
      </div>

      <div>
        <span class="field-label">Phone numbers</span>
        <PhoneNumberList v-model="phoneNumbers" />
      </div>
    </form>
  </div>
</template>

<script>
import PhoneNumberList from '../components/PhoneNumberList.vue'
import { getClient, updateClient, archiveClient } from '../api/clients'

export default {
  name: 'ClientManagement',
  components: { PhoneNumberList },
  props: {
    id: {
      type: [String, Number],
      required: true
    }
  },
  data() {
    return {
      firstName: '',
      lastName: '',
      email: '',
      phoneNumbers: [''],
      loading: false,
      saving: false,
      archiving: false,
      error: null
    }
  },
  created() {
    this.loadClient()
  },
  methods: {
    async loadClient() {
      this.loading = true
      this.error = null
      try {
        const client = await getClient(this.id)
        this.firstName = client.firstName || ''
        this.lastName = client.lastName || ''
        this.email = client.email || ''
        this.phoneNumbers = client.phoneNumbers && client.phoneNumbers.length
          ? [...client.phoneNumbers]
          : ['']
      } catch (err) {
        this.error = 'Failed to load client.'
      } finally {
        this.loading = false
      }
    },
    buildPayload() {
      return {
        firstName: this.firstName,
        lastName: this.lastName,
        email: this.email || null,
        phoneNumbers: this.phoneNumbers.filter(p => p && p.trim())
      }
    },
    async handleSave() {
      this.saving = true
      this.error = null
      try {
        await updateClient(this.id, this.buildPayload())
        this.goToDashboard()
      } catch (err) {
        this.error = 'Failed to save client.'
      } finally {
        this.saving = false
      }
    },
    async handleArchive() {
      const name = `${this.firstName} ${this.lastName}`.trim() || 'this client'
      const confirmed = window.confirm(
        `Archive ${name}? This client will be hidden from the dashboard.`
      )
      if (!confirmed) {
        return
      }

      this.archiving = true
      this.error = null
      try {
        await archiveClient(this.id)
        this.goToDashboard()
      } catch (err) {
        this.error = 'Failed to archive client.'
      } finally {
        this.archiving = false
      }
    },
    goToDashboard() {
      this.$router.push({ name: 'ClientDashboard' })
    }
  }
}
</script>
