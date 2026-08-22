export interface WeatherLocation {
  name: string;
  country?: string | null;
  admin1?: string | null;
  latitude: number;
  longitude: number;
  timezone: string;
}

export interface WeatherCurrent {
  temperatureC: number;
  apparentTemperatureC: number;
  humidityPercent: number;
  windSpeedKmh: number;
  windDirectionDegrees: number;
  condition: string;
  conditionIcon: string;
  isDay: boolean;
}

export interface WeatherDaily {
  date: string;
  temperatureMaxC: number;
  temperatureMinC: number;
  condition: string;
  conditionIcon: string;
}

export interface WeatherForecast {
  location: WeatherLocation;
  current: WeatherCurrent;
  daily: WeatherDaily[];
}
