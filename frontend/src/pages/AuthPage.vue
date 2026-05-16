<script setup lang="ts">
import { computed, reactive, ref } from 'vue';
import { KeyRound, LogIn, ShieldQuestion, UserPlus } from 'lucide-vue-next';
import AppFooter from '../core/components/AppFooter.vue';
import { authService } from '../core/services/authService';
import { sessionStore } from '../core/shared/sessionStore';
import { toastStore } from '../core/shared/toast';

const mode = ref<'login' | 'register' | 'recover'>('login');
const busy = ref(false);
const secretQuestions = [
  'Qual apelido da familia?',
  'Qual foi o nome do seu primeiro animal de estimacao?',
  'Em qual cidade voce nasceu?',
  'Qual e o nome da sua escola de infancia?',
  'Qual comida a sua familia mais gosta?',
  'Qual e o nome da sua rua de infancia?'
];
const form = reactive({
  name: '',
  userName: '',
  password: '',
  secretQuestion: secretQuestions[0],
  secretAnswer: '',
  newPassword: ''
});

const title = computed(() => mode.value === 'login' ? 'Entrar' : mode.value === 'register' ? 'Criar conta' : 'Recuperar senha');

async function submit() {
  busy.value = true;
  try {
    if (mode.value === 'login') {
      sessionStore.set(await authService.login({ userName: form.userName, password: form.password }));
      toastStore.show('Bem-vindo de volta.', 'success');
    } else if (mode.value === 'register') {
      sessionStore.set(await authService.register(form));
      toastStore.show('Conta criada com sucesso.', 'success');
    } else {
      await authService.recover({
        userName: form.userName,
        secretQuestion: form.secretQuestion,
        secretAnswer: form.secretAnswer,
        newPassword: form.newPassword
      });
      mode.value = 'login';
      toastStore.show('Senha atualizada.', 'success');
    }
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro inesperado.', 'error');
  } finally {
    busy.value = false;
  }
}
</script>

<template>
  <main class="auth-bg flex min-h-screen flex-col px-4 py-6 text-slate-950">
    <section class="mx-auto grid min-h-[calc(100vh-7rem)] w-full max-w-6xl flex-1 gap-8 md:grid-cols-[1fr_26rem] md:items-center">
      <div class="animate-in space-y-6">
        <div class="inline-flex items-center gap-2 rounded-full border border-white/80 bg-white/72 px-3 py-2 text-xs font-black uppercase text-teal-800 shadow-sm backdrop-blur">
          <ShieldQuestion class="h-4 w-4" />
          Familia, tarefas e compras
        </div>
        <div>
          <h1 class="max-w-xl text-5xl font-black tracking-normal text-slate-950 sm:text-6xl">Tudo Pronto</h1>
          <p class="mt-5 max-w-2xl text-base font-medium leading-7 text-slate-600 sm:text-lg sm:leading-8">
            Centralize as tarefas da casa e as compras da familia em listas simples de acompanhar. Compartilhe com quem mora com voce, deixe comentarios nos itens e marque cada etapa como concluida sem perder o combinado do dia.
          </p>
          <p class="mt-4 max-w-xl text-sm font-semibold leading-6 text-teal-800">
            Feito para uma rotina familiar pequena, rapida e organizada.
          </p>
        </div>
      </div>

      <form class="surface surface-lift animate-in p-5 sm:p-6" @submit.prevent="submit">
        <div class="mb-5 flex items-center justify-between">
          <div>
            <p class="kicker">Acesso familiar</p>
            <h2 class="text-2xl font-black">{{ title }}</h2>
          </div>
          <div class="grid h-12 w-12 place-items-center rounded-2xl bg-teal-50 text-teal-700 ring-1 ring-teal-100">
            <KeyRound class="h-6 w-6" />
          </div>
        </div>

        <div class="grid gap-3">
          <input v-if="mode === 'register'" v-model="form.name" class="field" placeholder="nome" autocomplete="name" required />
          <input v-model="form.userName" class="field" placeholder="username" autocomplete="username" required />
          <input v-if="mode !== 'recover'" v-model="form.password" class="field" placeholder="senha" type="password" required />
          <select v-if="mode !== 'login'" v-model="form.secretQuestion" class="field" required>
            <option v-for="question in secretQuestions" :key="question" :value="question">
              {{ question }}
            </option>
          </select>
          <input v-if="mode !== 'login'" v-model="form.secretAnswer" class="field" placeholder="resposta secreta" required />
          <input v-if="mode === 'recover'" v-model="form.newPassword" class="field" placeholder="nova senha" type="password" required />
        </div>

        <button class="btn-primary mt-5 w-full" :disabled="busy">
          <LogIn v-if="mode !== 'register'" class="h-5 w-5" />
          <UserPlus v-else class="h-5 w-5" />
          {{ busy ? 'Aguarde...' : title }}
        </button>

        <div class="mt-4 grid grid-cols-2 gap-2 text-sm">
          <button type="button" class="btn-secondary !min-h-11 !py-2" @click="mode = mode === 'register' ? 'login' : 'register'">
            {{ mode === 'register' ? 'Ja tenho conta' : 'Registrar' }}
          </button>
          <button type="button" class="btn-secondary !min-h-11 !py-2" @click="mode = mode === 'recover' ? 'login' : 'recover'">
            {{ mode === 'recover' ? 'Voltar' : 'Recuperar' }}
          </button>
        </div>
      </form>
    </section>
    <AppFooter />
  </main>
</template>
