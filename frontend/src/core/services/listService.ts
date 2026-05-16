import type { CommentSummary, HouseholdListType, ItemSummary, ListItemStatus, ListSummary, UserSummary } from '../models/list';
import { api } from './api';

export const listService = {
  lists() {
    return api<ListSummary[]>('/lists');
  },
  createList(title: string, type: HouseholdListType) {
    return api<ListSummary>('/lists', { method: 'POST', body: JSON.stringify({ title, type }) });
  },
  items(listId: string) {
    return api<ItemSummary[]>(`/lists/${listId}/items`);
  },
  createItem(listId: string, payload: { title: string; notes?: string; quantity: number }) {
    return api<ItemSummary>(`/lists/${listId}/items`, { method: 'POST', body: JSON.stringify(payload) });
  },
  status(itemId: string, status: ListItemStatus) {
    return api<boolean>(`/items/${itemId}/status`, { method: 'PATCH', body: JSON.stringify({ status }) });
  },
  comments(itemId: string) {
    return api<CommentSummary[]>(`/items/${itemId}/comments`);
  },
  comment(itemId: string, text: string) {
    return api<CommentSummary>(`/items/${itemId}/comments`, { method: 'POST', body: JSON.stringify({ text }) });
  },
  users(query: string) {
    return api<UserSummary[]>(`/users?query=${encodeURIComponent(query)}`);
  },
  addViewer(listId: string, viewerId: string) {
    return api<boolean>(`/lists/${listId}/viewers`, { method: 'POST', body: JSON.stringify({ viewerId }) });
  }
};
