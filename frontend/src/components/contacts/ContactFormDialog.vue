<script setup lang="ts">
import Dialog from 'primevue/dialog'
import { useToast } from 'primevue/usetoast'
import { ref, watch } from 'vue'

import { toApiError, type FieldErrors } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import type { Contact, ContactInput } from '@/types/contact'

import ContactForm from './ContactForm.vue'

const EMAIL_IN_USE = 'Contact.EmailAlreadyInUse'

const visible = defineModel<boolean>('visible', { required: true })

const props = defineProps<{ contact: Contact | null }>()

const emit = defineEmits<{ saved: [action: 'created' | 'updated'] }>()

const toast = useToast()
const saving = ref(false)
const serverErrors = ref<FieldErrors>({})

watch(visible, (isVisible) => {
  if (isVisible) {
    serverErrors.value = {}
  }
})

async function save(input: ContactInput): Promise<void> {
  saving.value = true

  try {
    if (props.contact) {
      await contactService.update(props.contact.id, input)
    } else {
      await contactService.create(input)
    }

    visible.value = false
    emit('saved', props.contact ? 'updated' : 'created')
  } catch (cause) {
    showFailure(cause)
  } finally {
    saving.value = false
  }
}

function showFailure(cause: unknown): void {
  const error = toApiError(cause)

  if (error.code === EMAIL_IN_USE) {
    serverErrors.value = { email: error.message }
  } else if (error.hasFieldErrors) {
    serverErrors.value = error.fieldErrors
  } else {
    toast.add({
      severity: 'error',
      summary: 'Não foi possível salvar',
      detail: error.message,
      life: 6000,
    })
  }
}
</script>

<template>
  <Dialog
    v-model:visible="visible"
    modal
    :header="contact ? 'Editar contato' : 'Novo contato'"
    :style="{ width: '30rem' }"
    :breakpoints="{ '640px': '94vw' }"
    :closable="!saving"
    :close-on-escape="!saving"
    :draggable="false"
  >
    <ContactForm
      :contact="contact"
      :saving="saving"
      :server-errors="serverErrors"
      @submit="save"
      @cancel="visible = false"
    />
  </Dialog>
</template>
