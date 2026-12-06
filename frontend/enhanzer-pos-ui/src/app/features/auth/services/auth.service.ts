import { inject, Injectable } from '@angular/core';
import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { map, catchError, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7026/api/Auth';

  constructor() { }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      request,
      {
        withCredentials: true
      }
    );
  }

  checkSession(): Observable<boolean> {
    return this.http.get(
      `${this.apiUrl}/session`,
      {
        withCredentials: true,
        responseType: 'text'
      }
    ).pipe(
      map(() => true),
      catchError(() => of(false))
    );
  }
}
