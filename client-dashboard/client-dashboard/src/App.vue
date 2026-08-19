<template>
  <div id="app">
    <b-navbar toggleable="lg" type="dark" class="custom-navbar shadow-sm">
      <div class="container">
        <b-navbar-brand to="/" class="brand-text">
          <b-icon icon="people-fill" class="mr-2"></b-icon>Porch Clients
        </b-navbar-brand>
        <b-navbar-toggle target="nav-collapse"></b-navbar-toggle>
        <b-collapse id="nav-collapse" is-nav>
          <b-navbar-nav class="ml-auto">
            <b-nav-item to="/" exact-active-class="active">Dashboard</b-nav-item>
          </b-navbar-nav>
        </b-collapse>
      </div>
    </b-navbar>
    
    <div class="main-content">
      <transition name="fade" mode="out-in">
        <router-view/>
      </transition>
    </div>
  </div>
</template>

<style lang="scss">
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap');

body {
  background-color: #f4f7fb !important;
}

#app {
  font-family: 'Inter', sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  color: #2c3e50;
  min-height: 100vh;
}

.custom-navbar {
  background: linear-gradient(135deg, #4e54c8 0%, #8f94fb 100%);
  padding: 1rem 0;
}

.brand-text {
  font-weight: 700;
  letter-spacing: 0.5px;
  display: flex;
  align-items: center;
}

.main-content {
  padding-top: 2rem;
  padding-bottom: 2rem;
}

/* Page Transition */
.fade-enter-active, .fade-leave-active {
  transition: opacity 0.3s ease, transform 0.3s ease;
}
.fade-enter, .fade-leave-to {
  opacity: 0;
  transform: translateY(10px);
}
</style>
