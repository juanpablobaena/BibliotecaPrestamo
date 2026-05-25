import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface PrestamoVigenteResponse {
  nombreSuscriptor: string;
  tituloLibro: string;
  fechaPrestamo: string;
}

@Injectable({
  providedIn: 'root'
})
export class InformesService {
  constructor(private http: HttpClient) {}

  getPrestamosVigentes(): Observable<PrestamoVigenteResponse[]> {
    return this.http.get<PrestamoVigenteResponse[]>(`${environment.apiUrl}/informes/prestamos-vigentes`);
  }
}
