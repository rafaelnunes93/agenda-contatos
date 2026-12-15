<script setup lang="ts">
import { computed } from 'vue'

import { initialsOf } from '@/domain/avatar'

const props = defineProps<{ name: string }>()

const initials = computed(() => initialsOf(props.name))
</script>

<template>
  <span class="avatar" aria-hidden="true">{{ initials }}</span>
</template>

<style scoped>
.avatar {
  display: inline-grid;
  flex: none;
  place-items: center;
  width: 2rem;
  height: 2rem;
  border-radius: 50%;
  background: var(--pen-wash);
  color: var(--pen-deep);
  font-size: 0.75rem;
  font-weight: 650;
  letter-spacing: 0.02em;
  user-select: none;
}
</style>
