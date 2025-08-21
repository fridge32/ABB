import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DateRange {
  startDate: string;
  endDate: string;
}

export interface DateRangeValidationRequest {
  trainingPeriod: DateRange;
  testingPeriod: DateRange;
  simulationPeriod: DateRange;
}

export interface DateRangeValidation {
  isValid: boolean;
  message: string;
  summary?: {
    training: { records: number; days: number; range: string };
    testing: { records: number; days: number; range: string };
    simulation: { records: number; days: number; range: string };
  };
  chartData?: {
    labels: string[];
    datasets: any[];
  };
}

@Injectable({
  providedIn: 'root'
})
export class DateRangesService {
  // Point to the controller route: api/DateRange
  private readonly apiUrl = 'http://localhost:5000/api/DateRange';

  constructor(private http: HttpClient) {}

  validateDateRanges(request: DateRangeValidationRequest): Observable<DateRangeValidation> {
    return this.http.post<DateRangeValidation>(`${this.apiUrl}/validate-ranges`, request);
  }
}
