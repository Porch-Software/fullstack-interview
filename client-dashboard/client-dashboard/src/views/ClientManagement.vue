<template>
  <div class="container max-w-700">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h2 class="page-title">{{ isEditMode ? 'Edit Client' : 'Create New Client' }}</h2>
      <b-button variant="light" class="btn-back text-muted" @click="goBack">
        <b-icon icon="arrow-left" class="mr-1"></b-icon>Back
      </b-button>
    </div>

    <b-alert v-if="error" show variant="danger" class="shadow-sm border-0">{{ error }}</b-alert>

    <b-card class="shadow-sm border-0 custom-card">
      <b-form @submit.prevent="saveClient">
        
        <div class="section-title">Personal Information</div>
        <b-row>
          <b-col md="6">
            <b-form-group label="First Name" label-class="font-weight-bold text-muted small text-uppercase">
              <b-form-input class="custom-input" v-model="client.firstName" required placeholder="e.g. Jane"></b-form-input>
            </b-form-group>
          </b-col>
          <b-col md="6">
            <b-form-group label="Last Name" label-class="font-weight-bold text-muted small text-uppercase">
              <b-form-input class="custom-input" v-model="client.lastName" required placeholder="e.g. Doe"></b-form-input>
            </b-form-group>
          </b-col>
        </b-row>

        <b-form-group label="Email Address" label-class="font-weight-bold text-muted small text-uppercase mt-2">
          <b-form-input class="custom-input" type="email" v-model="client.email" placeholder="jane.doe@example.com"></b-form-input>
        </b-form-group>

        <hr class="my-4" />
        
        <div class="d-flex justify-content-between align-items-center mb-3">
          <div class="section-title mb-0">Phone Numbers</div>
          <b-button variant="outline-primary" size="sm" class="rounded-pill px-3 font-weight-bold" @click="addPhoneNumber">
            <b-icon icon="plus"></b-icon> Add Number
          </b-button>
        </div>

        <transition-group name="list" tag="div">
          <div v-for="(phone, index) in client.phoneNumbers" :key="'phone-'+index" class="d-flex align-items-center mb-3 phone-row">
            <div class="phone-icon-bg mr-3">
              <b-icon icon="telephone-fill" class="text-primary"></b-icon>
            </div>
            <b-form-input class="custom-input mr-3" v-model="phone.number" placeholder="(555) 555-5555" required></b-form-input>
            <b-button variant="light" class="text-danger rounded-circle btn-icon shadow-sm" @click="removePhoneNumber(index)" v-b-tooltip.hover title="Remove number">
              <b-icon icon="trash"></b-icon>
            </b-button>
          </div>
        </transition-group>
        
        <div v-if="client.phoneNumbers.length === 0" class="text-center py-4 bg-light rounded text-muted mb-4 border">
          <b-icon icon="telephone" class="mb-2" font-scale="1.5"></b-icon>
          <br>No phone numbers added yet.
        </div>

        <hr class="my-4" />
        
        <div class="d-flex justify-content-between align-items-center">
          <b-button v-if="isEditMode" variant="outline-danger" class="rounded-pill px-4" @click="archiveClient">
            Archive Client
          </b-button>
          <div v-else></div> <!-- spacer -->
          
          <b-button type="submit" variant="primary" class="btn-save shadow px-5">
            {{ isEditMode ? 'Save Changes' : 'Create Client' }}
          </b-button>
        </div>
      </b-form>
    </b-card>
  </div>
</template>

<script>
import api from '../services/api';

export default {
  name: 'ClientManagement',
  data() {
    return {
      isEditMode: false,
      error: null,
      client: {
        firstName: '',
        lastName: '',
        email: '',
        phoneNumbers: []
      }
    };
  },
  async created() {
    const id = this.$route.params.id;
    if (id) {
      this.isEditMode = true;
      await this.fetchClient(id);
    }
  },
  methods: {
    async fetchClient(id) {
      try {
        const response = await api.getClient(id);
        this.client = response.data;
      } catch (err) {
        this.error = 'Failed to load client details.';
      }
    },
    addPhoneNumber() {
      this.client.phoneNumbers.push({ number: '' });
    },
    removePhoneNumber(index) {
      this.client.phoneNumbers.splice(index, 1);
    },
    async saveClient() {
      try {
        this.error = null;
        if (this.isEditMode) {
          await api.updateClient(this.client.id, this.client);
        } else {
          await api.createClient(this.client);
        }
        this.goBack();
      } catch (err) {
        this.error = 'Failed to save client.';
      }
    },
    async archiveClient() {
      if (confirm('Are you sure you want to archive this client?')) {
        try {
          await api.archiveClient(this.client.id);
          this.goBack();
        } catch (err) {
          this.error = 'Failed to archive client.';
        }
      }
    },
    goBack() {
      this.$router.push('/');
    }
  }
};
</script>

<style scoped>
.max-w-700 {
  max-width: 700px;
  margin: 0 auto;
}

.page-title {
  font-weight: 700;
  color: #2c3e50;
  margin-bottom: 0;
}

.btn-back {
  font-weight: 600;
  border-radius: 50px;
  transition: all 0.2s;
}
.btn-back:hover {
  background-color: #e2e8f0;
}

.custom-card {
  border-radius: 15px;
  padding: 1.5rem;
}

.section-title {
  font-weight: 700;
  font-size: 1.1rem;
  color: #4a5568;
  margin-bottom: 1.5rem;
}

.custom-input {
  background-color: #f7fafc;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 0.75rem 1rem;
  font-size: 1rem;
  transition: all 0.2s;
}

.custom-input:focus {
  background-color: #fff;
  border-color: #4e54c8;
  box-shadow: 0 0 0 3px rgba(78, 84, 200, 0.15);
}

.phone-icon-bg {
  width: 45px;
  height: 45px;
  background-color: #edf2f7;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.btn-icon {
  width: 45px;
  height: 45px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  padding: 0;
}

.btn-icon:hover {
  background-color: #fee2e2;
}

.btn-save {
  background: linear-gradient(135deg, #4e54c8 0%, #8f94fb 100%);
  border: none;
  font-weight: 600;
  padding: 0.75rem 2.5rem;
  border-radius: 50px;
  transition: transform 0.2s, box-shadow 0.2s;
}

.btn-save:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 15px rgba(78, 84, 200, 0.4) !important;
}

/* Animations */
.list-enter-active, .list-leave-active {
  transition: all 0.4s ease;
}
.list-enter, .list-leave-to {
  opacity: 0;
  transform: translateX(-30px);
}
</style>
