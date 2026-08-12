<template>
  <div id="app">
    <div id="nav">
      <router-link to="/">Clients</router-link>
    </div>
    <router-view/>
  </div>
</template>

<style lang="scss">
:root {
  --color-text: #243038;
  --color-primary: #1f6f78;
  --color-primary-hover: #18565d;
  --color-primary-soft: rgba(31, 111, 120, 0.12);
  --color-primary-ring: rgba(31, 111, 120, 0.28);
  --color-danger: #a0453a;
  --color-danger-hover: #82362d;
  --color-danger-soft: rgba(160, 69, 58, 0.12);
  --color-border: #c2cbd1;
  --color-border-soft: #e2e7eb;
  --color-surface: #ffffff;
  --color-page: #eef2f4;
  --color-muted: #5c6a73;
}

#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  color: var(--color-text);
  text-align: center;
  min-height: 100vh;
  background: var(--color-page);
}

#nav {
  padding: 1.25rem 1.5rem;
  background: var(--color-surface);
  border-bottom: 1px solid var(--color-border-soft);

  a {
    font-weight: bold;
    color: var(--color-text);
    text-decoration: none;

    &.router-link-exact-active {
      color: var(--color-primary);
    }
  }
}

button {
  font: inherit;
  cursor: pointer;
  border-radius: 12px;
  border: 1px solid var(--color-border);
  background: var(--color-surface);
  color: var(--color-text);
  padding: 0.5rem 0.9rem;
  transition: background 0.15s ease, border-color 0.15s ease, color 0.15s ease;

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

.btn-primary,
button[type="submit"]:not(.btn-save) {
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #fff;

  &:hover:not(:disabled) {
    background: var(--color-primary-hover);
    border-color: var(--color-primary-hover);
  }
}

.btn-danger {
  border-color: var(--color-danger);
  background: var(--color-danger);
  color: #fff;

  &:hover:not(:disabled) {
    background: var(--color-danger-hover);
    border-color: var(--color-danger-hover);
  }
}

/* Outline primary — Save */
.btn-save {
  border-color: var(--color-primary);
  background: var(--color-surface);
  color: var(--color-primary);

  &:hover:not(:disabled) {
    background: var(--color-primary-soft);
    border-color: var(--color-primary-hover);
    color: var(--color-primary-hover);
  }
}

/* Outline danger — Archive */
.btn-archive {
  border-color: var(--color-danger);
  background: var(--color-surface);
  color: var(--color-danger);

  &:hover:not(:disabled) {
    background: var(--color-danger-soft);
    border-color: var(--color-danger-hover);
    color: var(--color-danger-hover);
  }
}

.actions--split {
  justify-content: space-between;
}

.linkish {
  background: none;
  border: none;
  color: var(--color-text);
  text-decoration: underline;
  padding: 0;

  &:hover:not(:disabled) {
    background: none;
    color: var(--color-primary);
  }
}

input {
  font: inherit;
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 0.5rem 0.65rem;

  &:focus {
    outline: none;
    border-color: var(--color-primary);
    box-shadow: 0 0 0 2px var(--color-primary-ring);
  }
}

label,
.field-label {
  display: block;
  margin-bottom: 0.35rem;
  font-weight: 600;
  font-size: 0.9rem;
}

.page {
  max-width: 720px;
  margin: 0 auto;
  padding: 1.5rem;
  text-align: left;
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  margin-bottom: 1.5rem;

  h1 {
    margin: 0;
  }
}

.page-header-start {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 0.35rem;
}

.page-header .actions {
  margin-top: 0;
  flex-shrink: 0;
}

.client-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  text-align: left;
  background: var(--color-surface);
  border: 1px solid var(--color-border-soft);
  border-radius: 6px;
  padding: 1.25rem;

  input {
    width: 100%;
    box-sizing: border-box;
  }
}

.client-form + .client-list,
.client-form {
  margin-bottom: 1.5rem;
}

.actions {
  display: flex;
  gap: 0.75rem;
  margin-top: 0.5rem;
}

.error {
  color: var(--color-danger);
}

/* Mobile styles */
@media (max-width: 767px) {
  .page-header h1.hide-on-mobile {
    display: none;
  }

  .page-header:has(h1.hide-on-mobile) {
    justify-content: flex-end;
  }

  .page-header {
    flex-wrap: wrap;
  }
}
</style>
