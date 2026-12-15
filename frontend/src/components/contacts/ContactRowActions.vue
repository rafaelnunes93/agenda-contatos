<script setup lang="ts">
import Button from 'primevue/button'

import type { Contact } from '@/types/contact'

defineProps<{ contact: Contact }>()

const emit = defineEmits<{
  edit: [contact: Contact]
  remove: [contact: Contact]
}>()
</script>

<template>
  <div class="row-actions">
    <Button
      icon="pi pi-pencil"
      severity="secondary"
      variant="text"
      rounded
      :aria-label="`Editar ${contact.name}`"
      @click="emit('edit', contact)"
    />
    <Button
      icon="pi pi-trash"
      severity="danger"
      variant="text"
      rounded
      :aria-label="`Excluir ${contact.name}`"
      @click="emit('remove', contact)"
    />
  </div>
</template>

<style scoped>
.row-actions {
  display: flex;
  justify-content: flex-end;
  gap: 0.125rem;
}
</style>
