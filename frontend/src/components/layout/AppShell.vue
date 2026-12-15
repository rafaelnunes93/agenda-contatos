<script setup lang="ts">
import AppLogo from './AppLogo.vue'
import UserMenu from './UserMenu.vue'
</script>

<template>
  <div class="shell">
    <header class="shell__header">
      <div class="shell__bar">
        <AppLogo />
        <UserMenu />
      </div>
    </header>

    <main class="shell__main">
      <slot />
    </main>
  </div>
</template>

<style scoped>
.shell__header {
  position: sticky;
  top: 0;
  z-index: 10;
  border-bottom: 1px solid var(--rule);
  background: var(--sheet);
}

.shell__bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  max-width: var(--page-width);
  height: 4rem;
  margin: 0 auto;
  padding: 0 1.5rem;
}

.shell__main {
  max-width: var(--page-width);
  margin: 0 auto;
  padding: 2.5rem 1.5rem 4rem;
}

@media (max-width: 560px) {
  .shell__bar {
    padding: 0 1rem;
  }

  .shell__main {
    padding: 1.5rem 1rem 3rem;
  }
}
</style>
