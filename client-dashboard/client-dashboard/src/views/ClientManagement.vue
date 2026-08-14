<template>
  <div class="management">
    <div v-if="loading">Loading client...</div>
    <div v-else-if="error" class="error">{{ error }}</div>
    <div v-else>
      <h1>Edit Client</h1>

      <div class="form-row">
        <input v-model="client.firstName" placeholder="First Name" />
        <input v-model="client.lastName" placeholder="Last Name" />
        <input v-model="client.middleName" placeholder="Middle Name (optional)" />
      </div>
      <div class="form-row">
        <input v-model="client.contactEmail" placeholder="Email" />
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
          :class="{ selected: client.imageOption === option.key }"
          @click="client.imageOption = option.key"
        />
      </div>

      <h3>Phone Numbers</h3>
      <div v-for="(phone, index) in client.phoneNumbers" :key="index" class="form-row">
        <input v-model="phone.phoneNumber" placeholder="Phone Number" />
        <input v-model="phone.phoneType" placeholder="Type (Mobile, Home, Work)" />
        <button class="btn btn-danger" @click="client.phoneNumbers.splice(index, 1)">Remove</button>
      </div>
      <button class="btn" @click="addPhoneNumber">+ Add Phone Number</button>

      <div class="form-actions">
        <button class="btn btn-primary" @click="save">Save</button>
        <button class="btn btn-danger" @click="archive">Archive Client</button>
      </div>
    </div>
  </div>
</template>

<script>
import clientService from '../services/clientService'
import { clientImageOptions } from '../assets/clients'

export default {
  name: 'ClientManagement',
  data() {
    return {
      client: null,
      loading: true,
      error: null,
      imageOptions: clientImageOptions
    }
  },
  created() {
    this.fetchClient()
  },
  methods: {
    async fetchClient() {
      this.loading = true
      this.error = null
      try {
        const response = await clientService.getClient(this.$route.params.id)
        this.client = response.data
      } catch (err) {
        this.error = 'Failed to load client.'
      } finally {
        this.loading = false
      }
    },
    addPhoneNumber() {
      this.client.phoneNumbers.push({ phoneNumber: '', phoneType: '' })
    },
    async save() {
      try {
        await clientService.updateClient(this.$route.params.id, this.client)
        this.$router.push({ name: 'Dashboard' })
      } catch (err) {
        this.error = 'Failed to save client.'
      }
    },
    async archive() {
      try {
        await clientService.archiveClient(this.$route.params.id)
        this.$router.push({ name: 'Dashboard' })
      } catch (err) {
        this.error = 'Failed to archive client.'
      }
    }
  }
}
</script>

<style scoped>
.management {
  max-width: 600px;
  margin: 0 auto;
  padding: 20px;
  text-align: left;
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
  margin-top: 16px;
  display: flex;
  gap: 8px;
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
