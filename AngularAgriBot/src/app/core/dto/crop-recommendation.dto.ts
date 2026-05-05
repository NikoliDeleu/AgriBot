import { SoilType } from './crop.dto';

export type RecommendationPurpose = 'personal' | 'profit';

export interface CropRecommendationRequestDto {
  userId?: string;
  purpose: RecommendationPurpose;
  localityId: number;
  latitude?: number | null;
  longitude?: number | null;
  seasonId: number;
  soilTypeId: SoilType;
  seededAreaHectares: number;
  budgetMdl?: number | null;
}

export interface CropRecommendationItemDto {
  cropName: string;
  personalScore: number;
  profitabilityScore: number;
}
