export enum SoilType {
  Chernozem = 1,
  Sandy = 2,
  Clay = 3,
  Loamy = 4
}

export interface CropDto {
  id: number;
  name: string;
  optimalSoilType: SoilType;
  minTemperature: number;
  maxTemperature: number;
  avgYieldPerHa: number;
  seedPricePerHectareMdl: number;
  productPricePerTonMdl: number;
  likeabilityModifier: number;
  suitableSeasonId: number;
}

export interface CreateCropDto {
  name: string;
  optimalSoilType: SoilType;
  minTemperature: number;
  maxTemperature: number;
  avgYieldPerHa: number;
  seedPricePerHectareMdl: number;
  productPricePerTonMdl: number;
  likeabilityModifier: number;
  suitableSeasonId: number;
}

export interface UpdateCropDto extends CreateCropDto {}
