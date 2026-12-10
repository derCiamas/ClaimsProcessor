import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';

export interface ClaimDto {
  id: string;
  customerName: string;
  status: string;
  amount: number;
}

@Injectable({ providedIn: 'root' })
export class ClaimsService {
  constructor(private http: HttpClient) {}

  search(term$: Observable<string>): Observable<ClaimDto[]> {
    return of([]);
  }
}
