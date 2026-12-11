import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CreatePartsRequest, PartsRequest, RequestStatus } from '../models/parts-request';

@Injectable({ providedIn: 'root' })
export class PartsRequestService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/parts-requests`;

  getAll(status?: RequestStatus): Observable<PartsRequest[]> {
    const params: Record<string, string> = status ? { status } : {};
    return this.http.get<PartsRequest[]>(this.baseUrl, { params });
  }

  create(body: CreatePartsRequest): Observable<PartsRequest> {
    return this.http.post<PartsRequest>(this.baseUrl, body);
  }

  changeStatus(id: number, status: RequestStatus): Observable<PartsRequest> {
    return this.http.patch<PartsRequest>(`${this.baseUrl}/${id}/status`, { status });
  }
}
