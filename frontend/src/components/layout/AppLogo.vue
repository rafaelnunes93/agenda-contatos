<template>
  <span class="logo">
    <svg class="logo__mark" viewBox="0 0 32 32" aria-hidden="true">
      <rect class="logo__page" x="4" y="3" width="24" height="26" rx="3" />
      <path class="logo__rules" d="M14 11h10M14 16h10M14 21h10" />
      <path class="logo__margin" d="M10.500 3v26" />
    </svg>
    <span class="logo__name">Agenda</span>
  </span>
</template>

<style scoped>
.logo {
  display: inline-flex;
  align-items: center;
  gap: 0.6rem;
  color: var(--ink);
}

.logo__mark {
  width: 1.75rem;
  height: 1.75rem;
}

.logo__page {
  fill: var(--pen);
}

.logo__rules {
  stroke: #ffffff;
  stroke-width: 1.6;
  stroke-linecap: round;
  opacity: 0.85;
}

.logo__margin {
  stroke: var(--margin);
  stroke-width: 1.6;
}

.logo__name {
  font-size: 1.25rem;
  font-stretch: var(--wide);
  font-weight: 700;
  letter-spacing: -0.02em;
}
</style>
