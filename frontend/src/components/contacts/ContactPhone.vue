<script setup lang="ts">
import { computed } from 'vue'

import { formatPhone, isMobile } from '@/domain/phone'

const props = defineProps<{ phone: string }>()

const mobile = computed(() => isMobile(props.phone))
</script>

<template>
  <a class="phone tabular" :href="`tel:+55${phone}`" :title="mobile ? 'Celular' : 'Telefone fixo'">
    <i :class="mobile ? 'pi pi-mobile' : 'pi pi-phone'" aria-hidden="true" />
    <span class="sr-only">{{ mobile ? 'Celular' : 'Fixo' }}:</span>
    {{ formatPhone(phone) }}
  </a>
</template>

<style scoped>
.phone {
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  color: var(--ink);
  text-decoration: none;
  white-space: nowrap;
}

.phone i {
  font-size: 0.875rem;
  color: var(--ink-faint);
}

.phone:hover {
  color: var(--pen);
}
</style>
