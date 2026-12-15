<script setup lang="ts">
import type { Contact } from '@/types/contact'

import ContactPhone from './ContactPhone.vue'
import ContactRowActions from './ContactRowActions.vue'

defineProps<{ contact: Contact; letter?: string | null }>()

const emit = defineEmits<{
  edit: [contact: Contact]
  remove: [contact: Contact]
}>()
</script>

<template>
  <article class="contact-card">
    <span class="contact-card__index" aria-hidden="true">{{ letter }}</span>

    <h3 class="contact-card__name">{{ contact.name }}</h3>

    <ContactRowActions
      class="contact-card__actions"
      :contact="contact"
      @edit="emit('edit', $event)"
      @remove="emit('remove', $event)"
    />

    <div class="contact-card__details">
      <a class="contact-card__email" :href="`mailto:${contact.email}`">{{ contact.email }}</a>
      <ContactPhone :phone="contact.phone" />
    </div>
  </article>
</template>

<style scoped>
.contact-card {
  display: grid;
  grid-template-columns: 2.75rem minmax(0, 1fr) auto;
  grid-template-areas:
    'index name actions'
    'index details details';
  align-items: center;
  column-gap: 0.875rem;
  padding-right: 0.5rem;
}

.contact-card__index {
  grid-area: index;
  align-self: stretch;
  padding-top: 1rem;
  border-right: 1px solid var(--margin);
  color: var(--pen);
  font-size: 1.25rem;
  font-stretch: var(--wide);
  font-weight: 750;
  line-height: 1.2;
  text-align: center;
}

.contact-card__name {
  grid-area: name;
  padding-top: 0.625rem;
  font-size: 1rem;
  font-weight: 600;
  overflow-wrap: anywhere;
}

.contact-card__actions {
  grid-area: actions;
  padding-top: 0.375rem;
}

.contact-card__details {
  display: flex;
  grid-area: details;
  flex-direction: column;
  align-items: flex-start;
  gap: 0.2rem;
  min-width: 0;
  padding-bottom: 0.875rem;
}

.contact-card__email {
  max-width: 100%;
  color: var(--ink-soft);
  font-size: 0.9375rem;
  text-decoration: none;
  overflow-wrap: anywhere;
}
</style>
