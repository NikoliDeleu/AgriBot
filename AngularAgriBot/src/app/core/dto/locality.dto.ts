export interface LocalityDto {
  id: number;
  name: string;
  region: string;
  latitude: number;
  longitude: number;
  averageSoilFertility: number;
}

export interface CreateLocalityDto {
  name: string;
  region: string;
  latitude: number;
  longitude: number;
  averageSoilFertility: number;
}

export interface UpdateLocalityDto extends CreateLocalityDto {}
