import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface Libro {
  codigo: string;
  titulo: string;
  autor: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class LibrosService {
  private baseUrl = `${environment.apiUrl}/libros`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Libro[]> {
    return this.http.get<ApiResponse<Libro[]>>(this.baseUrl).pipe(
      map(response => response.data)
    );
  }

  getByCodigo(codigo: string): Observable<Libro> {
    return this.http.get<ApiResponse<Libro>>(`${this.baseUrl}/${codigo}`).pipe(
      map(response => response.data)
    );
  }

  create(libro: Libro): Observable<any> {
    return this.http.post(this.baseUrl, libro);
  }

  update(codigo: string, libro: Libro): Observable<any> {
    return this.http.put(`${this.baseUrl}/${codigo}`, libro);
  }

  delete(codigo: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${codigo}`);
  }
}
