export interface YieldPredictionRequestDto {
  cropId: number;
  localityId: number;
  seasonId: number;
  soilTypeId: number;
  seededAreaHectares: number;
}

export interface YieldPredictionResponseDto {
  id: number;
  cropName: string;
  seasonName: string;
  seededAreaHectares: number;
  estimatedYieldTons: number;
  confidencePercent: number;
  createdAt: string;
}
