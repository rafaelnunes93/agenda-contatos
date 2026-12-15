<script setup lang="ts">
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import { watch } from 'vue'

import FormField from '@/components/base/FormField.vue'
import PhoneInput from '@/components/base/PhoneInput.vue'
import { useForm } from '@/composables/useForm'
import { contactValidators, toContactInput } from '@/domain/contact'
import { normalizePhone } from '@/domain/phone'
import type { FieldErrors } from '@/services/apiError'
import type { Contact, ContactInput } from '@/types/contact'

const props = defineProps<{
  contact?: Contact | null
  saving?: boolean
  serverErrors?: FieldErrors
}>()

const emit = defineEmits<{
  submit: [input: ContactInput]
  cancel: []
}>()

const { values, errors, validate, validateField, clearError, applyServerErrors } =
  useForm<ContactInput>(
    {
      name: props.contact?.name ?? '',
      email: props.contact?.email ?? '',
      phone: normalizePhone(props.contact?.phone ?? ''),
    },
    contactValidators,
  )

watch(
  () => props.serverErrors,
  (serverErrors) => applyServerErrors(serverErrors ?? {}),
)

function onSubmit(): void {
  if (validate()) {
    emit('submit', toContactInput(values))
  }
}
</script>

<template>
  <form class="contact-form" novalidate @submit.prevent="onSubmit">
    <FormField v-slot="field" label="Nome" input-id="contact-name" :error="errors.name">
      <InputText
        v-model="values.name"
        v-bind="field"
        autocomplete="off"
        maxlength="120"
        placeholder="Nome e sobrenome"
        autofocus
        fluid
        @input="clearError('name')"
        @blur="validateField('name')"
      />
    </FormField>

    <FormField v-slot="field" label="E-mail" input-id="contact-email" :error="errors.email">
      <InputText
        v-model="values.email"
        v-bind="field"
        type="email"
        inputmode="email"
        autocomplete="off"
        maxlength="254"
        placeholder="nome@exemplo.com"
        fluid
        @input="clearError('email')"
        @blur="validateField('email')"
      />
    </FormField>

    <FormField
      v-slot="field"
      label="Telefone"
      input-id="contact-phone"
      hint="Com DDD. Fixo ou celular."
      :error="errors.phone"
    >
      <PhoneInput
        v-model="values.phone"
        v-bind="field"
        fluid
        @input="clearError('phone')"
        @blur="validateField('phone')"
      />
    </FormField>

    <footer class="contact-form__actions">
      <Button
        type="button"
        label="Cancelar"
        severity="secondary"
        variant="text"
        :disabled="saving"
        @click="emit('cancel')"
      />
      <Button
        type="submit"
        :label="contact ? 'Salvar alterações' : 'Adicionar contato'"
        :loading="saving"
      />
    </footer>
  </form>
</template>

<style scoped>
.contact-form {
  display: flex;
  flex-direction: column;
  gap: 1.125rem;
  padding-top: 0.25rem;
}

.contact-form__actions {
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
  margin-top: 0.5rem;
}
</style>
