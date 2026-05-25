import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface Prestamo {
  documento: string;
  codigoLibro: string;
  fechaPrestamo: string;
  fechaDevolucion: string | null;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class PrestamosService {
  private baseUrl = `${environment.apiUrl}/prestamos`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Prestamo[]> {
    return this.http.get<ApiResponse<Prestamo[]>>(this.baseUrl).pipe(
      map(response => response.data)
    );
  }

  create(prestamo: Prestamo): Observable<any> {
    return this.http.post(this.baseUrl, prestamo);
  }

  update(prestamo: Prestamo): Observable<any> {
    return this.http.put(this.baseUrl, prestamo);
  }

  delete(prestamo: Prestamo): Observable<any> {
    return this.http.request('DELETE', this.baseUrl, { body: prestamo });
  }
}
