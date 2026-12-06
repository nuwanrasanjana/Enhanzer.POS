import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Location } from '../models/location.model';

@Injectable({
  providedIn: 'root'
})
export class LocationService {
  private readonly http = inject(HttpClient)
  private readonly apiUrl = 'https://localhost:7026/api/Location'

  constructor() { }
  getLocations(): Observable<Location[]> {
    return this.http.get<Location[]>(this.apiUrl,
      {
        withCredentials: true
      }
    )
  }
}
