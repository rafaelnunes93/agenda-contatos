<script setup lang="ts">
import InputText from 'primevue/inputtext'
import { nextTick, ref, watch } from 'vue'

import { formatPhone, normalizePhone } from '@/domain/phone'

const digits = defineModel<string>({ required: true })

const display = ref(formatPhone(digits.value))

watch(digits, (value) => {
  display.value = formatPhone(value)
})

async function onInput(typed: string | undefined): Promise<void> {
  const normalized = normalizePhone(typed ?? '')

  display.value = typed ?? ''
  digits.value = normalized

  await nextTick()
  display.value = formatPhone(normalized)
}
</script>

<template>
  <InputText
    :model-value="display"
    type="tel"
    inputmode="tel"
    autocomplete="tel-national"
    placeholder="(11) 98888-7777"
    @update:model-value="onInput"
  />
</template>
