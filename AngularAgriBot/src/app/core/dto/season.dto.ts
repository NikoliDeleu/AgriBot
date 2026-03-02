export interface SeasonDto {
  id: number;
  name: string;
  averageTemperature: number;
}

export enum Season {
  Winter = 0,
  Spring = 1,
  Summer = 2,
  Autumn = 3
}

export interface CreateSeasonDto {
  name: string;
  averageTemperature: number;
}

export interface UpdateSeasonDto extends CreateSeasonDto {}
