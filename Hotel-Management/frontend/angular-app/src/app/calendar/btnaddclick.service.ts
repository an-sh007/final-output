
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CalendarItem } from './calendaritem.model';

@Injectable({ providedIn: 'root' })
export class BtnAddClickService {
  private apiUrl = '/api/calendaritem';

  constructor(private http: HttpClient) {}

  getItems(): Observable<CalendarItem[]> {
    return this.http.post<CalendarItem[]>(`${this.apiUrl}/GetItems`, {});
  }

  addBooking(item: CalendarItem): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/AddBooking`, item);
  }

  deleteBooking(index: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/DeleteBooking`, { Index: index });
  }
}