export type HouseholdListType = 1 | 2;
export type ListItemStatus = 1 | 2 | 3 | 4 | 5;

export interface ListSummary {
  id: string;
  title: string;
  type: HouseholdListType;
  isOwner: boolean;
  pendingCount: number;
  doneCount: number;
}

export interface ItemSummary {
  id: string;
  title: string;
  notes?: string;
  quantity: number;
  status: ListItemStatus;
  createdBy: string;
  commentCount: number;
}

export interface CommentSummary {
  id: string;
  text: string;
  author: string;
  createdAtUtc: string;
}

export interface UserSummary {
  id: string;
  name: string;
  userName: string;
}
