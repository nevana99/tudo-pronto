<script setup lang="ts">
import { LogOut, Sparkles } from 'lucide-vue-next';
import AppFooter from './AppFooter.vue';
import { sessionStore } from '../shared/sessionStore';

defineEmits<{ logout: [] }>();
</script>

<template>
  <main class="page-bg flex min-h-screen flex-col px-4 pb-8 pt-4 text-slate-950 sm:px-6 sm:pt-6">
    <header class="sticky top-3 z-30 mx-auto mb-5 flex w-full max-w-6xl items-center justify-between rounded-[1.6rem] border border-white/70 bg-white/72 px-3 py-3 shadow-xl shadow-slate-900/6 backdrop-blur-xl sm:px-4">
      <div class="flex items-center gap-3">
        <div class="brand-mark">
          <Sparkles class="h-6 w-6" />
        </div>
        <div class="min-w-0">
          <h1 class="text-xl font-black tracking-normal">Tudo Pronto</h1>
          <p class="truncate text-xs font-black uppercase text-teal-700">{{ sessionStore.session?.name ?? sessionStore.session?.userName }}</p>
        </div>
      </div>
      <button class="icon-button" title="Sair" @click="$emit('logout')">
        <LogOut class="h-5 w-5" />
      </button>
    </header>
    <div class="flex-1">
      <slot />
    </div>
    <AppFooter />
  </main>
</template>
