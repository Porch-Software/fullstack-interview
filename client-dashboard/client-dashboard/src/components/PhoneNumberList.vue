<template>
  <div class="phone-number-list">
    <div
      v-for="(phone, index) in phones"
      :key="index"
      class="phone-row"
    >
      <input
        type="tel"
        maxlength="50"
        :value="phone"
        placeholder="Phone number"
        @input="updatePhone(index, $event.target.value)"
      />
      <button
        type="button"
        class="btn-danger btn-remove"
        aria-label="Remove phone"
        @click="removePhone(index)"
      >
        x
      </button>
    </div>

    <button type="button" class="btn-primary btn-add" @click="addPhone">
      + Add Phone Number
    </button>
  </div>
</template>

<script>
export default {
  name: 'PhoneNumberList',
  props: {
    value: {
      type: Array,
      default: () => []
    }
  },
  computed: {
    phones() {
      return this.value
    }
  },
  methods: {
    emitChange(next) {
      this.$emit('input', next)
    },
    addPhone() {
      this.emitChange([...this.phones, ''])
    },
    removePhone(index) {
      const next = this.phones.slice()
      next.splice(index, 1)
      this.emitChange(next)
    },
    updatePhone(index, phone) {
      const next = this.phones.slice()
      next[index] = phone
      this.emitChange(next)
    }
  }
}
</script>

<style lang="scss" scoped>
.phone-number-list {
  text-align: left;
}

.phone-row {
  display: flex;
  gap: 0.5rem;
  align-items: center;
  margin-bottom: 0.5rem;

  input {
    flex: 1;
  }
}

.btn-remove {
  width: 2rem;
  height: 2rem;
  min-width: 2rem;
  padding: 0;
  border-radius: 50%;
  line-height: 1;
}

.btn-add {
  margin-top: 0.35rem;
}
</style>
