import { reactive } from 'vue';

export type ToastKind = 'success' | 'error' | 'info';

export interface ToastMessage {
  id: number;
  kind: ToastKind;
  text: string;
}

export const toastStore = reactive({
  items: [] as ToastMessage[],
  show(text: string, kind: ToastKind = 'info') {
    const id = Date.now();
    this.items.push({ id, kind, text });
    window.setTimeout(() => {
      this.items = this.items.filter(item => item.id !== id);
    }, 3200);
  }
});
