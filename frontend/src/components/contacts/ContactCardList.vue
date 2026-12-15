<script setup lang="ts">
import { computed } from 'vue'

import { leadingLetters } from '@/domain/letterIndex'
import type { Contact } from '@/types/contact'

import ContactCard from './ContactCard.vue'

const props = defineProps<{ contacts: Contact[]; loading?: boolean }>()

const letters = computed(() => leadingLetters(props.contacts.map((contact) => contact.name)))

const emit = defineEmits<{
  edit: [contact: Contact]
  remove: [contact: Contact]
}>()
</script>

<template>
  <ul class="contact-cards" :class="{ 'contact-cards--loading': loading }" :aria-busy="loading">
    <li v-for="(contact, index) in contacts" :key="contact.id" class="contact-cards__item">
      <ContactCard
        :contact="contact"
        :letter="letters[index]"
        @edit="emit('edit', $event)"
        @remove="emit('remove', $event)"
      />
    </li>
  </ul>
</template>

<style scoped>
.contact-cards {
  margin: 0;
  padding: 0;
  list-style: none;
  transition: opacity 0.15s ease;
}

.contact-cards--loading {
  opacity: 0.55;
  pointer-events: none;
}

.contact-cards__item + .contact-cards__item {
  border-top: 1px solid var(--rule-soft);
}
</style>
