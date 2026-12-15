<script setup lang="ts">
import Menu from 'primevue/menu'
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'

import InitialsAvatar from '@/components/base/InitialsAvatar.vue'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()
const menu = ref<InstanceType<typeof Menu>>()

const firstName = computed(() => auth.user?.name.split(' ')[0] ?? '')

const items = [
  {
    label: 'Sair',
    icon: 'pi pi-sign-out',
    command: async () => {
      auth.logout()
      await router.push({ name: 'login' })
    },
  },
]
</script>

<template>
  <div v-if="auth.user" class="user-menu">
    <button
      class="user-menu__trigger"
      type="button"
      aria-haspopup="true"
      aria-controls="user-menu"
      @click="menu?.toggle($event)"
    >
      <InitialsAvatar :name="auth.user.name" />
      <span class="user-menu__name">{{ firstName }}</span>
      <i class="pi pi-chevron-down" aria-hidden="true" />
    </button>

    <Menu id="user-menu" ref="menu" class="user-menu__popup" :model="items" popup append-to="self">
      <template #start>
        <div class="user-menu__identity">
          <strong>{{ auth.user.name }}</strong>
          <span>{{ auth.user.email }}</span>
        </div>
      </template>
    </Menu>
  </div>
</template>

<style scoped>
.user-menu {
  position: relative;
}

.user-menu :deep(.user-menu__popup) {
  top: calc(100% + 0.375rem) !important;
  right: 0;
  left: auto !important;
  min-width: 13rem;
}

.user-menu__trigger {
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.25rem 0.625rem 0.25rem 0.25rem;
  border: 1px solid transparent;
  border-radius: 999px;
  background: transparent;
  color: var(--ink);
  cursor: pointer;
  transition:
    background-color 0.15s ease,
    border-color 0.15s ease;
}

.user-menu__trigger:hover {
  border-color: var(--rule);
  background: var(--sheet);
}

.user-menu__trigger i {
  font-size: 0.6875rem;
  color: var(--ink-faint);
}

.user-menu__name {
  font-size: 0.9375rem;
  font-weight: 600;
}

.user-menu__identity {
  display: flex;
  flex-direction: column;
  padding: 0.75rem 1rem 0.5rem;
  border-bottom: 1px solid var(--rule-soft);
  font-size: 0.875rem;
}

.user-menu__identity span {
  color: var(--ink-soft);
  font-size: 0.8125rem;
}

@media (max-width: 480px) {
  .user-menu__name {
    display: none;
  }
}
</style>
