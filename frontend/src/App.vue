<script setup lang="ts">
import ConfirmDialog from 'primevue/confirmdialog'
import Toast from 'primevue/toast'
import { RouterView } from 'vue-router'
</script>

<template>
  <RouterView />
  <Toast position="bottom-right" />
  <ConfirmDialog
    :draggable="false"
    :style="{ width: '26rem' }"
    :breakpoints="{ '640px': '94vw' }"
  />
</template>
