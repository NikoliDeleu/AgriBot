export interface UserHistoryItemDto {
  id: number;
  actionType: string;
  title: string;
  description: string;
  relatedId: number | null;
  relatedType: string | null;
  additionalData: string | null;
  createdAt: string;
}

export interface UserHistoryPagedResponseDto {
  items: UserHistoryItemDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface CurrentUserInfoDto {
  userId: string;
  email: string | null;
  role: string | null;
}

export interface NotificationSubscriptionStatusDto {
  isSubscribed: boolean;
  message: string;
}
