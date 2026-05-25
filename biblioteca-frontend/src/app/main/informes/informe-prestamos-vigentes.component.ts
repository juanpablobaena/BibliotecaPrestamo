import { Component, OnInit } from '@angular/core';
import { InformesService, PrestamoVigenteResponse } from '../../services/informes.service';

@Component({
  selector: 'app-informe-prestamos-vigentes',
  templateUrl: './informe-prestamos-vigentes.component.html',
  styleUrls: ['./informe-prestamos-vigentes.component.css']
})
export class InformePrestamosVigentesComponent implements OnInit {
  prestamos: PrestamoVigenteResponse[] = [];
  loading = false;
  error = false;

  constructor(private informesService: InformesService) {}

  ngOnInit(): void {
    this.cargarPrestamos();
  }

  cargarPrestamos(): void {
    this.loading = true;
    this.error = false;
    this.informesService.getPrestamosVigentes().subscribe({
      next: (data) => {
        this.prestamos = data;
        this.loading = false;
      },
      error: () => {
        this.error = true;
        this.loading = false;
      }
    });
  }
}
