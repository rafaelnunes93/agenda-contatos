<script setup lang="ts">
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import Password from 'primevue/password'
import { computed, ref } from 'vue'
import { RouterLink, useRoute, useRouter, type RouteLocationRaw } from 'vue-router'

import FormField from '@/components/base/FormField.vue'
import AuthLayout from '@/components/layout/AuthLayout.vue'
import { useForm } from '@/composables/useForm'
import { required } from '@/domain/validation'
import { toApiError } from '@/services/apiError'
import { useAuthStore } from '@/stores/auth'
import type { Credentials } from '@/types/auth'

const DEMO_ACCOUNT: Credentials = { email: 'demo@agenda.dev', password: 'Demo@1234' }
const demoAccountEnabled = import.meta.env.VITE_DEMO_ACCOUNT === 'true'

const auth = useAuthStore()
const route = useRoute()
const router = useRouter()

const { values, errors, validate, clearError } = useForm<Credentials>(
  { email: '', password: '' },
  { email: required('Informe o e-mail.'), password: required('Informe a senha.') },
)

const submitting = ref(false)
const failure = ref<string | null>(null)
const sessionExpired = computed(() => route.query.expired === '1' && !failure.value)

async function submit(): Promise<void> {
  if (!validate()) {
    return
  }

  submitting.value = true
  failure.value = null

  try {
    await auth.login({ email: values.email.trim(), password: values.password })
    await router.replace(redirectTarget())
  } catch (cause) {
    failure.value = toApiError(cause).message
  } finally {
    submitting.value = false
  }
}

function redirectTarget(): RouteLocationRaw {
  const { redirect } = route.query
  const isInternalPath = typeof redirect === 'string' && /^\/(?!\/)/.test(redirect)

  return isInternalPath ? redirect : { name: 'contacts' }
}

function enterWithDemoAccount(): Promise<void> {
  Object.assign(values, DEMO_ACCOUNT)
  return submit()
}
</script>

<template>
  <AuthLayout title="Entrar" subtitle="Acesse sua agenda de contatos.">
    <form class="auth-form" novalidate @submit.prevent="submit">
      <Message v-if="sessionExpired" severity="warn" :closable="false">
        Sua sessão expirou. Entre de novo para continuar.
      </Message>
      <Message v-if="failure" severity="error" :closable="false">{{ failure }}</Message>

      <FormField v-slot="field" label="E-mail" input-id="login-email" :error="errors.email">
        <InputText
          v-model="values.email"
          v-bind="field"
          type="email"
          inputmode="email"
          autocomplete="username"
          autofocus
          fluid
          @input="clearError('email')"
        />
      </FormField>

      <FormField v-slot="field" label="Senha" input-id="login-password" :error="errors.password">
        <Password
          v-model="values.password"
          :input-id="field.id"
          :invalid="field.invalid"
          :input-props="{
            autocomplete: 'current-password',
            'aria-describedby': field['aria-describedby'],
          }"
          :feedback="false"
          toggle-mask
          fluid
          @input="clearError('password')"
        />
      </FormField>

      <Button type="submit" label="Entrar" :loading="submitting" fluid />
    </form>

    <p class="auth-switch">
      Ainda não tem conta?
      <RouterLink :to="{ name: 'register' }">Criar conta</RouterLink>
    </p>

    <div v-if="demoAccountEnabled" class="auth-demo">
      <p>Só quer conhecer? Use a conta de demonstração, que já vem com alguns contatos.</p>
      <Button
        label="Entrar com a conta demo"
        icon="pi pi-arrow-right"
        icon-pos="right"
        severity="secondary"
        variant="outlined"
        size="small"
        :disabled="submitting"
        @click="enterWithDemoAccount"
      />
    </div>
  </AuthLayout>
</template>

<style scoped src="@/styles/auth-form.css" />
