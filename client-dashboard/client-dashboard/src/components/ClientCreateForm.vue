<template>
  <form
    id="client-create-form"
    class="client-form"
    @submit.prevent="onSubmit"
  >
    <div>
      <label for="create-firstName">First name</label>
      <input id="create-firstName" v-model.trim="firstName" required />
    </div>

    <div>
      <label for="create-lastName">Last name</label>
      <input id="create-lastName" v-model.trim="lastName" required />
    </div>

    <div>
      <label for="create-email">Email</label>
      <input id="create-email" v-model.trim="email" type="email" />
    </div>

    <div>
      <span class="field-label">Phone numbers</span>
      <PhoneNumberList v-model="phoneNumbers" />
    </div>
  </form>
</template>

<script>
import PhoneNumberList from './PhoneNumberList.vue'

export default {
  name: 'ClientCreateForm',
  components: { PhoneNumberList },
  data() {
    return {
      firstName: '',
      lastName: '',
      email: '',
      phoneNumbers: ['']
    }
  },
  methods: {
    onSubmit() {
      this.$emit('submit', {
        firstName: this.firstName,
        lastName: this.lastName,
        email: this.email || null,
        phoneNumbers: this.phoneNumbers.filter(p => p && p.trim())
      })
    }
  }
}
</script>
