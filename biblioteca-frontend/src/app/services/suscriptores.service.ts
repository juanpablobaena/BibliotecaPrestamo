import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface Suscriptor {
  documento: string;
  nombre: string;
  direccion: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class SuscriptoresService {
  private baseUrl = `${environment.apiUrl}/suscriptores`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Suscriptor[]> {
    return this.http.get<ApiResponse<Suscriptor[]>>(this.baseUrl).pipe(
      map(response => response.data)
    );
  }

  getByDocumento(documento: string): Observable<Suscriptor> {
    return this.http.get<ApiResponse<Suscriptor>>(`${this.baseUrl}/${documento}`).pipe(
      map(response => response.data)
    );
  }

  create(suscriptor: Suscriptor): Observable<any> {
    return this.http.post(this.baseUrl, suscriptor);
  }

  update(documento: string, suscriptor: Suscriptor): Observable<any> {
    return this.http.put(`${this.baseUrl}/${documento}`, suscriptor);
  }

  delete(documento: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${documento}`);
  }
}
