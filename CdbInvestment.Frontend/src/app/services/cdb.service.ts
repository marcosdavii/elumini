import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CalculateCdbRequest, CalculateCdbResponse } from '../models/cdb';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CdbService {
  private readonly baseUrl = `${environment.apiBaseUrl}/api/cdb/calculate`;

  constructor(private readonly http: HttpClient) {}

  calculate(initialValue: number, months: number): Observable<CalculateCdbResponse> {
    const payload: CalculateCdbRequest = { initialValue, months };
    return this.http.post<CalculateCdbResponse>(this.baseUrl, payload);
  }
}
