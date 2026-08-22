import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { WeatherForecast } from '../models/weather.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class WeatherService {
  private readonly baseUrl = `${environment.apiUrl}/weather`;

  constructor(private http: HttpClient) {}

  getWeatherByCity(city: string): Observable<WeatherForecast> {
    const params = new HttpParams().set('city', city.trim());
    return this.http.get<WeatherForecast>(this.baseUrl, { params });
  }

  getWeatherByCoordinates(latitude: number, longitude: number): Observable<WeatherForecast> {
    const params = new HttpParams()
      .set('latitude', String(latitude))
      .set('longitude', String(longitude));
    return this.http.get<WeatherForecast>(this.baseUrl, { params });
  }
}
