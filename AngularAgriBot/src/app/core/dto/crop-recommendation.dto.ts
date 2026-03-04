import { SoilType } from './crop.dto';

export type RecommendationPurpose = 'personal' | 'profit';

export interface CropRecommendationRequestDto {
  purpose: RecommendationPurpose;
  localityId: number;
  seasonId: number;
  soilTypeId: SoilType;
  seededAreaHectares: number;
  budgetMdl: number | null;
}

export interface CropRecommendationItemDto {
  cropName: string;
  personalScore: number;
  profitabilityScore: number;
}
