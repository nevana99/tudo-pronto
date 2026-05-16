<script setup lang="ts">
import AppShell from './core/components/AppShell.vue';
import ConfirmDialog from './core/components/ConfirmDialog.vue';
import ToastHost from './core/components/ToastHost.vue';
import { sessionStore } from './core/shared/sessionStore';
import AuthPage from './pages/AuthPage.vue';
import DashboardPage from './pages/DashboardPage.vue';

function logout() {
  sessionStore.clear();
}
</script>

<template>
  <AuthPage v-if="!sessionStore.session" />
  <AppShell v-else @logout="logout">
    <DashboardPage />
  </AppShell>
  <ToastHost />
  <ConfirmDialog />
</template>
