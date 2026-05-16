import { reactive } from 'vue';

type Resolver = (value: boolean) => void;

export const confirmStore = reactive({
  open: false,
  title: '',
  message: '',
  resolver: null as Resolver | null,
  ask(title: string, message: string) {
    this.title = title;
    this.message = message;
    this.open = true;
    return new Promise<boolean>(resolve => {
      this.resolver = resolve;
    });
  },
  answer(value: boolean) {
    this.open = false;
    this.resolver?.(value);
    this.resolver = null;
  }
});
