<script setup lang="ts">
import { AlertTriangle } from 'lucide-vue-next';
import { confirmStore } from '../shared/confirm';
</script>

<template>
  <div v-if="confirmStore.open" class="fixed inset-0 z-40 grid place-items-end bg-slate-950/45 p-4 backdrop-blur-sm sm:place-items-center">
    <section class="surface animate-in w-full max-w-md p-5">
      <div class="mb-4 flex items-start gap-3">
        <div class="grid h-11 w-11 shrink-0 place-items-center rounded-2xl bg-amber-100 text-amber-700 ring-1 ring-amber-200">
          <AlertTriangle class="h-5 w-5" />
        </div>
        <div>
          <h2 class="text-lg font-bold text-slate-950">{{ confirmStore.title }}</h2>
          <p class="mt-1 text-sm leading-6 text-slate-600">{{ confirmStore.message }}</p>
        </div>
      </div>
      <div class="grid grid-cols-2 gap-3">
        <button class="btn-secondary" @click="confirmStore.answer(false)">Cancelar</button>
        <button class="btn-primary" @click="confirmStore.answer(true)">Confirmar</button>
      </div>
    </section>
  </div>
</template>
