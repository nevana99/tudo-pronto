<script setup lang="ts">
import { CheckCircle2, Info, XCircle } from 'lucide-vue-next';
import { toastStore } from '../shared/toast';
</script>

<template>
  <div class="fixed left-4 right-4 top-4 z-50 grid gap-3 sm:left-auto sm:w-96">
    <div
      v-for="toast in toastStore.items"
      :key="toast.id"
      class="surface animate-in flex items-center gap-3 px-4 py-3 text-sm font-bold ring-1"
      :class="toast.kind === 'error' ? 'text-rose-700 ring-rose-100' : toast.kind === 'success' ? 'text-teal-800 ring-teal-100' : 'text-slate-700 ring-slate-100'"
    >
      <XCircle v-if="toast.kind === 'error'" class="h-5 w-5 shrink-0" />
      <CheckCircle2 v-else-if="toast.kind === 'success'" class="h-5 w-5 shrink-0" />
      <Info v-else class="h-5 w-5 shrink-0" />
      <span>{{ toast.text }}</span>
    </div>
  </div>
</template>
