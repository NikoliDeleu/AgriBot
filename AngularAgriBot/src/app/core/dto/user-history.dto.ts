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
  userId?: string;
  email: string | null;
  role: string | null;
  telegramHandle?: string | null;
  isSubscribedToNotifications?: boolean;
  hasLinkedTelegram?: boolean;
}

export interface UserProfileUpdateResponseDto {
  message: string;
  telegramHandle?: string | null;
  isSubscribedToNotifications: boolean;
  hasLinkedTelegram?: boolean;
}

export interface UserProfileUpdateDto {
  telegramHandle?: string | null;
  isSubscribedToNotifications: boolean;
}

export interface LegacyNotificationSubscriptionStatusDto {
  // Legacy type kept for compatibility if older endpoints are still used elsewhere.
  isSubscribed: boolean;
  message: string;
}
