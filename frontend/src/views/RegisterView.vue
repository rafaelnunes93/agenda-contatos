<script setup lang="ts">
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import Password from 'primevue/password'
import { ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'

import FormField from '@/components/base/FormField.vue'
import AuthLayout from '@/components/layout/AuthLayout.vue'
import { useForm } from '@/composables/useForm'
import { validateEmail, validateName, validatePassword } from '@/domain/validation'
import { toApiError } from '@/services/apiError'
import { useAuthStore } from '@/stores/auth'
import type { Registration } from '@/types/auth'

const EMAIL_TAKEN = 'User.EmailAlreadyRegistered'

const auth = useAuthStore()
const router = useRouter()

const { values, errors, validate, validateField, clearError, applyServerErrors } =
  useForm<Registration>(
    { name: '', email: '', password: '' },
    { name: validateName, email: validateEmail, password: validatePassword },
  )

const submitting = ref(false)
const failure = ref<string | null>(null)

async function submit(): Promise<void> {
  if (!validate()) {
    return
  }

  submitting.value = true
  failure.value = null

  try {
    await auth.register({
      name: values.name.trim(),
      email: values.email.trim(),
      password: values.password,
    })
    await router.replace({ name: 'contacts' })
  } catch (cause) {
    showFailure(cause)
  } finally {
    submitting.value = false
  }
}

function showFailure(cause: unknown): void {
  const error = toApiError(cause)

  if (error.code === EMAIL_TAKEN) {
    applyServerErrors({ email: error.message })
  } else if (error.hasFieldErrors) {
    applyServerErrors(error.fieldErrors)
  } else {
    failure.value = error.message
  }
}
</script>

<template>
  <AuthLayout title="Criar conta" subtitle="Leva menos de um minuto.">
    <form class="auth-form" novalidate @submit.prevent="submit">
      <Message v-if="failure" severity="error" :closable="false">{{ failure }}</Message>

      <FormField v-slot="field" label="Seu nome" input-id="register-name" :error="errors.name">
        <InputText
          v-model="values.name"
          v-bind="field"
          autocomplete="name"
          maxlength="120"
          autofocus
          fluid
          @input="clearError('name')"
          @blur="validateField('name')"
        />
      </FormField>

      <FormField v-slot="field" label="E-mail" input-id="register-email" :error="errors.email">
        <InputText
          v-model="values.email"
          v-bind="field"
          type="email"
          inputmode="email"
          autocomplete="email"
          maxlength="254"
          fluid
          @input="clearError('email')"
          @blur="validateField('email')"
        />
      </FormField>

      <FormField
        v-slot="field"
        label="Senha"
        input-id="register-password"
        hint="Pelo menos 8 caracteres, com letras e números."
        :error="errors.password"
      >
        <Password
          v-model="values.password"
          :input-id="field.id"
          :invalid="field.invalid"
          :input-props="{
            autocomplete: 'new-password',
            'aria-describedby': field['aria-describedby'],
          }"
          :feedback="false"
          toggle-mask
          fluid
          @input="clearError('password')"
        />
      </FormField>

      <Button type="submit" label="Criar conta" :loading="submitting" fluid />
    </form>

    <p class="auth-switch">
      Já tem conta?
      <RouterLink :to="{ name: 'login' }">Entrar</RouterLink>
    </p>
  </AuthLayout>
</template>

<style scoped src="@/styles/auth-form.css" />
