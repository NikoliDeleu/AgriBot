export interface CultureDto {
  id: number;
  name: string;
  description?: string;
  cropIds: number[];
}

export interface CreateCultureDto {
  name: string;
  description?: string;
  cropIds: number[];
}

export interface UpdateCultureDto extends CreateCultureDto {}
