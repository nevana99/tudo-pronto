<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue';
import { Check, ClipboardList, MessageCircle, PackageCheck, Plus, Search, Send, Share2, ShoppingBasket, UsersRound } from 'lucide-vue-next';
import type { HouseholdListType, ItemSummary, ListItemStatus, ListSummary, UserSummary } from '../core/models/list';
import { listService } from '../core/services/listService';
import { confirmStore } from '../core/shared/confirm';
import { toastStore } from '../core/shared/toast';

const lists = ref<ListSummary[]>([]);
const items = ref<ItemSummary[]>([]);
const activeListId = ref<string>('');
const loading = ref(false);
const creating = reactive({ title: '', type: 1 as HouseholdListType });
const newItem = reactive({ title: '', notes: '', quantity: 1 });
const share = reactive({ query: '', results: [] as UserSummary[] });
const commentText = ref('');
const selectedItem = ref<ItemSummary | null>(null);

const todoLists = computed(() => lists.value.filter(list => list.type === 1));
const buyLists = computed(() => lists.value.filter(list => list.type === 2));
const activeList = computed(() => lists.value.find(list => list.id === activeListId.value));
const pendingItems = computed(() => items.value.filter(item => item.status !== 3 && item.status !== 4));
const doneItems = computed(() => items.value.filter(item => item.status === 3 || item.status === 4));

onMounted(loadLists);

async function loadLists() {
  loading.value = true;
  try {
    lists.value = await listService.lists();
    activeListId.value ||= lists.value[0]?.id ?? '';
    if (activeListId.value) await loadItems(activeListId.value);
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao carregar listas.', 'error');
  } finally {
    loading.value = false;
  }
}

async function loadItems(listId: string) {
  activeListId.value = listId;
  items.value = await listService.items(listId);
  selectedItem.value = null;
}

async function createList() {
  if (!creating.title.trim()) return;
  try {
    const created = await listService.createList(creating.title, creating.type);
    lists.value.push(created);
    creating.title = '';
    await loadItems(created.id);
    toastStore.show('Lista criada.', 'success');
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao criar lista.', 'error');
  }
}

async function createItem() {
  if (!activeListId.value || !newItem.title.trim()) return;
  try {
    const created = await listService.createItem(activeListId.value, { ...newItem });
    items.value.unshift(created);
    newItem.title = '';
    newItem.notes = '';
    newItem.quantity = 1;
    await loadLists();
    toastStore.show('Item adicionado.', 'success');
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao adicionar item.', 'error');
  }
}

async function updateStatus(item: ItemSummary) {
  const doneStatus: ListItemStatus = activeList.value?.type === 2 ? 4 : 3;
  const next = item.status === doneStatus ? 1 : doneStatus;
  if (next !== 1 && !await confirmStore.ask('Atualizar status', `Marcar "${item.title}" como pronto?`)) return;

  try {
    await listService.status(item.id, next);
    item.status = next;
    await loadLists();
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao alterar status.', 'error');
  }
}

async function searchUsers() {
  if (share.query.trim().length < 2) {
    share.results = [];
    return;
  }
  share.results = await listService.users(share.query);
}

async function addViewer(user: UserSummary) {
  if (!activeListId.value) return;
  try {
    await listService.addViewer(activeListId.value, user.id);
    share.query = '';
    share.results = [];
    toastStore.show(`${user.name} pode comentar e alterar status.`, 'success');
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao compartilhar.', 'error');
  }
}

async function sendComment() {
  if (!selectedItem.value || !commentText.value.trim()) return;
  try {
    await listService.comment(selectedItem.value.id, commentText.value);
    selectedItem.value.commentCount += 1;
    commentText.value = '';
    toastStore.show('Comentario enviado.', 'success');
  } catch (error) {
    toastStore.show(error instanceof Error ? error.message : 'Erro ao comentar.', 'error');
  }
}
</script>

<template>
  <section class="mx-auto grid max-w-6xl gap-4 lg:grid-cols-[19rem_1fr_20rem]">
    <aside class="surface surface-lift animate-in p-4 lg:sticky lg:top-28 lg:self-start">
      <form class="grid gap-3" @submit.prevent="createList">
        <label class="grid gap-2">
          <span class="kicker">Nova lista</span>
          <input v-model="creating.title" class="field" placeholder="Ex: Semana da casa" />
        </label>
        <div class="grid grid-cols-2 gap-2 rounded-3xl bg-slate-100/80 p-1">
          <button type="button" class="btn-secondary !min-h-10 !border-transparent !py-2 !shadow-none" :class="{ '!bg-white !text-teal-800 !shadow-sm': creating.type === 1 }" @click="creating.type = 1">Tarefas</button>
          <button type="button" class="btn-secondary !min-h-10 !border-transparent !py-2 !shadow-none" :class="{ '!bg-white !text-teal-800 !shadow-sm': creating.type === 2 }" @click="creating.type = 2">Compras</button>
        </div>
        <button class="btn-primary"><Plus class="h-4 w-4" />Criar</button>
      </form>

      <div class="mt-6 space-y-5">
        <div>
          <h2 class="mb-2 flex items-center gap-2 text-xs font-black uppercase text-slate-400">
            <ClipboardList class="h-4 w-4" />A fazer
          </h2>
          <button v-for="list in todoLists" :key="list.id" class="list-button" :class="list.id === activeListId ? 'list-button-active' : 'list-button-idle'" @click="loadItems(list.id)">
            <span class="flex items-center justify-between gap-3">
              <strong class="block truncate text-sm">{{ list.title }}</strong>
              <span class="rounded-full bg-white/20 px-2 py-1 text-xs font-black">{{ list.pendingCount }}</span>
            </span>
            <span class="mt-1 block text-xs opacity-80">{{ list.doneCount }} concluidos</span>
          </button>
        </div>
        <div>
          <h2 class="mb-2 flex items-center gap-2 text-xs font-black uppercase text-slate-400">
            <ShoppingBasket class="h-4 w-4" />Comprar
          </h2>
          <button v-for="list in buyLists" :key="list.id" class="list-button" :class="list.id === activeListId ? 'list-button-active' : 'list-button-idle'" @click="loadItems(list.id)">
            <span class="flex items-center justify-between gap-3">
              <strong class="block truncate text-sm">{{ list.title }}</strong>
              <span class="rounded-full bg-white/20 px-2 py-1 text-xs font-black">{{ list.pendingCount }}</span>
            </span>
            <span class="mt-1 block text-xs opacity-80">{{ list.doneCount }} comprados</span>
          </button>
        </div>
      </div>
    </aside>

    <section class="animate-in space-y-4">
      <div class="surface surface-lift overflow-hidden p-4 sm:p-5">
        <div class="mb-4 flex items-center justify-between gap-3">
          <div class="min-w-0">
            <p class="kicker">{{ activeList?.type === 2 ? 'Lista de compras' : 'Lista de tarefas' }}</p>
            <h2 class="section-title truncate">{{ activeList?.title ?? 'Crie sua primeira lista' }}</h2>
          </div>
          <div class="status-pill">{{ doneItems.length }}/{{ items.length }}</div>
        </div>

        <form v-if="activeList" class="grid gap-3 sm:grid-cols-[1fr_5rem_auto]" @submit.prevent="createItem">
          <input v-model="newItem.title" class="field" :placeholder="activeList.type === 2 ? 'Arroz, leite...' : 'Lavar roupas...'" />
          <input v-model.number="newItem.quantity" class="field" type="number" min="1" />
          <button class="btn-primary"><Plus class="h-4 w-4" />Adicionar</button>
          <input v-model="newItem.notes" class="field sm:col-span-3" placeholder="observacao opcional" />
        </form>
        <div v-else class="rounded-[1.5rem] border border-dashed border-slate-200 bg-white/55 p-5 text-sm font-medium text-slate-500">
          Crie uma lista para comecar a organizar a casa.
        </div>
      </div>

      <div class="grid gap-3">
        <article v-for="item in pendingItems" :key="item.id" class="item-card">
          <button class="check-button" title="Alterar status" @click="updateStatus(item)">
            <Check class="h-5 w-5" />
          </button>
          <div class="min-w-0 flex-1">
            <div class="flex items-start justify-between gap-3">
              <div class="min-w-0">
                <h3 class="font-bold">{{ item.title }}</h3>
                <p class="mt-1 text-sm font-medium text-slate-500">{{ item.quantity }} un. por {{ item.createdBy }}</p>
              </div>
              <button class="icon-button !h-10 !w-10" title="Comentar" @click="selectedItem = item">
                <MessageCircle class="h-4 w-4" />
              </button>
            </div>
            <p v-if="item.notes" class="mt-2 text-sm leading-6 text-slate-600">{{ item.notes }}</p>
          </div>
        </article>

        <div v-if="activeList && !pendingItems.length && !doneItems.length" class="surface p-6 text-center">
          <PackageCheck class="mx-auto mb-3 h-10 w-10 text-teal-700" />
          <h3 class="font-black text-slate-900">Tudo limpo por aqui</h3>
          <p class="mt-1 text-sm font-medium text-slate-500">Adicione o primeiro item para essa lista ganhar vida.</p>
        </div>

        <details v-if="doneItems.length" class="surface p-4">
          <summary class="cursor-pointer text-sm font-black text-slate-600">Prontos</summary>
          <button v-for="item in doneItems" :key="item.id" class="mt-3 flex w-full items-center justify-between rounded-2xl border border-emerald-100 bg-emerald-50/80 px-3 py-3 text-left text-emerald-900 transition hover:bg-emerald-100" @click="updateStatus(item)">
            <span class="font-semibold line-through">{{ item.title }}</span>
            <Check class="h-4 w-4" />
          </button>
        </details>
      </div>
    </section>

    <aside class="animate-in space-y-4 lg:sticky lg:top-28 lg:self-start">
      <section class="surface surface-lift p-4">
        <div class="mb-3 flex items-center gap-2">
          <Share2 class="h-5 w-5 text-teal-700" />
          <h2 class="font-black">Compartilhar</h2>
        </div>
        <div class="relative">
          <Search class="pointer-events-none absolute left-4 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
          <input v-model="share.query" class="field !pl-12" placeholder="buscar username" @input="searchUsers" />
        </div>
        <div class="mt-3 grid gap-2">
          <button v-for="user in share.results" :key="user.id" class="btn-secondary justify-start !py-2" @click="addViewer(user)">
            <UsersRound class="h-4 w-4 shrink-0" />
            <span class="min-w-0 text-left">
              <strong class="block truncate">{{ user.name }}</strong>
              <small class="block truncate text-xs text-slate-400">@{{ user.userName }}</small>
            </span>
          </button>
        </div>
      </section>

      <section class="surface surface-lift p-4">
        <div class="mb-3 flex items-center gap-2">
          <MessageCircle class="h-5 w-5 text-teal-700" />
          <h2 class="font-black">Comentarios</h2>
        </div>
        <p class="mb-3 text-sm font-medium text-slate-500">{{ selectedItem?.title ?? 'Selecione um item' }}</p>
        <form class="grid gap-3" @submit.prevent="sendComment">
          <textarea v-model="commentText" class="field min-h-28 resize-none" :disabled="!selectedItem" placeholder="Escreva um comentario"></textarea>
          <button class="btn-primary" :disabled="!selectedItem"><Send class="h-4 w-4" />Enviar</button>
        </form>
      </section>
    </aside>
  </section>
</template>
