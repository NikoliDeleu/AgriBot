export enum SoilType {
  Chernozem = 0,
  Loam = 1,
  Sand = 2,
  Clay = 3
}

export interface CropDto {
  id: number;
  name: string;
  optimalSoilType: SoilType;
  minTemperature: number;
  maxTemperature: number;
  avgYieldPerHa: number;
  suitableSeasonId: number;
}

export interface CreateCropDto {
  name: string;
  optimalSoilType: SoilType;
  minTemperature: number;
  maxTemperature: number;
  avgYieldPerHa: number;
  suitableSeasonId: number;
}

export interface UpdateCropDto extends CreateCropDto {}
