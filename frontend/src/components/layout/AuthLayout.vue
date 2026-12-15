<script setup lang="ts">
import { leadingLetters } from '@/domain/letterIndex'

import AppLogo from './AppLogo.vue'

defineProps<{ title: string; subtitle: string }>()

const ALPHABET = [...'ABCDEFGHIJKLMNOPQRSTUVWXYZ']

const entries = [
  { name: 'Adriana Monteiro', phone: '(11) 98754-1203' },
  { name: 'Bruno Carvalho', phone: '(21) 99632-0187' },
  { name: 'Caio Brandão', phone: '(19) 99870-4412' },
  { name: 'Camila Nogueira', phone: '(31) 3245-6677' },
  { name: 'Diego Falcão', phone: '(48) 99112-7365' },
  { name: 'Elaine Prates', phone: '(51) 98440-3021' },
]

const letters = leadingLetters(entries.map((entry) => entry.name))
</script>

<template>
  <div class="auth">
    <aside class="auth__page">
      <div class="auth__sheet">
        <AppLogo />

        <p class="auth__headline">Nome, e-mail e telefone de quem importa, em ordem.</p>

        <ul class="auth__entries" aria-hidden="true">
          <li v-for="(entry, index) in entries" :key="entry.name" class="auth__entry">
            <span class="auth__letter">{{ letters[index] }}</span>
            <span class="auth__name">{{ entry.name }}</span>
            <span class="auth__phone tabular">{{ entry.phone }}</span>
          </li>
        </ul>
      </div>

      <ol class="auth__tabs" aria-hidden="true">
        <li v-for="letter in ALPHABET" :key="letter">{{ letter }}</li>
      </ol>
    </aside>

    <main class="auth__content">
      <div class="auth__panel">
        <AppLogo class="auth__logo-mobile" />
        <h1 class="auth__title">{{ title }}</h1>
        <p class="auth__subtitle">{{ subtitle }}</p>
        <slot />
      </div>
    </main>
  </div>
</template>

<style scoped>
.auth {
  --margin-offset: 5rem;

  display: grid;
  grid-template-columns: minmax(0, 5fr) minmax(0, 6fr);
  min-height: 100vh;
}

.auth__page {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 2.25rem;
  background: var(--sheet);
}

.auth__sheet {
  display: flex;
  flex-direction: column;
  padding: 2.5rem 2.5rem 3rem calc(var(--margin-offset) + 1.5rem);
  background: linear-gradient(var(--margin), var(--margin)) var(--margin-offset) 0 / 1px 100%
    no-repeat;
}

.auth__headline {
  max-width: 16ch;
  margin-top: auto;
  padding-top: 3rem;
  font-size: clamp(1.875rem, 3.1vw, 2.75rem);
  font-stretch: var(--wide);
  font-weight: 700;
  line-height: 1.12;
  letter-spacing: -0.025em;
}

.auth__entries {
  margin: 2.5rem -2.5rem auto calc((var(--margin-offset) + 1.5rem) * -1);
  padding: 0;
  border-top: 1px solid var(--rule);
  list-style: none;
}

.auth__entry {
  display: grid;
  grid-template-columns: var(--margin-offset) minmax(0, 1fr) auto;
  align-items: center;
  height: 3.25rem;
  padding-right: 2.5rem;
  border-bottom: 1px solid var(--rule);
}

.auth__letter {
  color: var(--pen);
  font-size: 1.375rem;
  font-stretch: var(--wide);
  font-weight: 750;
  text-align: center;
}

.auth__name {
  padding-left: 1.5rem;
  overflow: hidden;
  font-weight: 600;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.auth__phone {
  color: var(--ink-soft);
}

.auth__tabs {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  margin: 0;
  padding: 1.25rem 0;
  background: var(--pen);
  color: #ffffff;
  font-size: 0.6875rem;
  font-weight: 650;
  line-height: 1;
  list-style: none;
  text-align: center;
}

.auth__content {
  display: grid;
  place-items: center;
  padding: 2.5rem 1.5rem;
}

.auth__panel {
  width: min(100%, 23.5rem);
}

.auth__logo-mobile {
  display: none;
  margin-bottom: 2rem;
}

.auth__title {
  font-size: 1.875rem;
  font-stretch: var(--wide);
  font-weight: 700;
  letter-spacing: -0.02em;
  line-height: 1.15;
}

.auth__subtitle {
  margin: 0.5rem 0 2rem;
  color: var(--ink-soft);
}

@media (max-width: 1100px) {
  .auth__phone {
    display: none;
  }
}

@media (max-width: 860px) {
  .auth {
    grid-template-columns: 1fr;
  }

  .auth__page {
    display: none;
  }

  .auth__logo-mobile {
    display: inline-flex;
  }

  .auth__content {
    align-items: start;
    padding-top: 3rem;
  }
}
</style>
