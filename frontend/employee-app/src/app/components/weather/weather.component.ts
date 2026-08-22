import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WeatherService } from '../../services/weather.service';
import { WeatherForecast } from '../../models/weather.model';

@Component({
  selector: 'app-weather',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './weather.component.html',
  styleUrl: './weather.component.css'
})
export class WeatherComponent implements OnInit {
  city = 'London';
  forecast: WeatherForecast | null = null;
  loading = false;
  locating = false;
  errorMessage = '';

  constructor(private weatherService: WeatherService) {}

  ngOnInit(): void {
    this.search();
  }

  search(): void {
    if (!this.city.trim()) {
      this.errorMessage = 'Enter a city name.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.forecast = null;

    this.weatherService.getWeatherByCity(this.city).subscribe({
      next: (forecast) => {
        this.forecast = forecast;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err.error?.message ?? 'Could not load weather. Is the API running?';
      }
    });
  }

  useMyLocation(): void {
    if (!navigator.geolocation) {
      this.errorMessage = 'Geolocation is not supported in this browser.';
      return;
    }

    this.locating = true;
    this.errorMessage = '';
    this.forecast = null;

    navigator.geolocation.getCurrentPosition(
      (position) => {
        this.weatherService
          .getWeatherByCoordinates(position.coords.latitude, position.coords.longitude)
          .subscribe({
            next: (forecast) => {
              this.forecast = forecast;
              this.city = forecast.location.name;
              this.locating = false;
            },
            error: (err) => {
              this.locating = false;
              this.errorMessage = err.error?.message ?? 'Could not load weather for your location.';
            }
          });
      },
      () => {
        this.locating = false;
        this.errorMessage = 'Location permission denied or unavailable.';
      },
      { enableHighAccuracy: false, timeout: 10000 }
    );
  }

  locationLabel(location: WeatherForecast['location']): string {
    const parts = [location.name, location.admin1, location.country].filter(Boolean);
    return parts.join(', ');
  }

  formatDate(date: string): string {
    return new Date(`${date}T12:00:00`).toLocaleDateString(undefined, {
      weekday: 'short',
      month: 'short',
      day: 'numeric'
    });
  }

  windDirection(degrees: number): string {
    const directions = ['N', 'NE', 'E', 'SE', 'S', 'SW', 'W', 'NW'];
    const index = Math.round(degrees / 45) % 8;
    return directions[index];
  }
}
