export interface AlertDto {
  id: number;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
}

export interface MarkAlertAsReadResponseDto {
  message: string;
}