import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PrestamosService, Prestamo } from '../../services/prestamos.service';

@Component({
  selector: 'app-prestamos',
  templateUrl: './prestamos.component.html',
  styleUrls: ['./prestamos.component.css']
})
export class PrestamosComponent implements OnInit {
  prestamoForm: FormGroup;
  prestamos: Prestamo[] = [];
  selectedPrestamo: Prestamo | null = null;
  successMessage = '';
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private prestamosService: PrestamosService
  ) {
    this.prestamoForm = this.fb.group({
      documento: ['', [Validators.required, Validators.maxLength(15)]],
      codigoLibro: ['', [Validators.required, Validators.maxLength(6)]],
      fechaPrestamo: ['', [Validators.required]],
      fechaDevolucion: ['']
    });
  }

  ngOnInit(): void {
    this.listar();
  }

  listar(): void {
    this.prestamosService.getAll().subscribe({
      next: (data) => {
        this.prestamos = data;
      },
      error: () => {
        this.showError('Error al obtener los préstamos.');
      }
    });
  }

  agregar(): void {
    if (this.prestamoForm.invalid) return;
    this.clearMessages();

    const prestamo = this.buildPrestamo();
    this.prestamosService.create(prestamo).subscribe({
      next: () => {
        this.showSuccess('Préstamo registrado exitosamente.');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.handleError(err);
      }
    });
  }

  actualizar(): void {
    if (this.prestamoForm.invalid || !this.selectedPrestamo) return;
    this.clearMessages();

    const prestamo = this.buildPrestamo();
    this.prestamosService.update(prestamo).subscribe({
      next: () => {
        this.showSuccess('Préstamo actualizado exitosamente.');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.handleError(err);
      }
    });
  }

  eliminar(): void {
    if (!this.selectedPrestamo) return;
    this.clearMessages();

    const prestamo = this.buildPrestamo();
    this.prestamosService.delete(prestamo).subscribe({
      next: () => {
        this.showSuccess('Préstamo eliminado exitosamente.');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.handleError(err);
      }
    });
  }

  seleccionar(prestamo: Prestamo): void {
    this.selectedPrestamo = prestamo;
    this.clearMessages();
    this.prestamoForm.patchValue({
      documento: prestamo.documento,
      codigoLibro: prestamo.codigoLibro,
      fechaPrestamo: prestamo.fechaPrestamo,
      fechaDevolucion: prestamo.fechaDevolucion || ''
    });
  }

  limpiar(): void {
    this.prestamoForm.reset();
    this.selectedPrestamo = null;
    this.clearMessages();
  }

  isSelected(prestamo: Prestamo): boolean {
    if (!this.selectedPrestamo) return false;
    return (
      this.selectedPrestamo.documento === prestamo.documento &&
      this.selectedPrestamo.codigoLibro === prestamo.codigoLibro &&
      this.selectedPrestamo.fechaPrestamo === prestamo.fechaPrestamo
    );
  }

  private buildPrestamo(): Prestamo {
    const formValue = this.prestamoForm.value;
    return {
      documento: formValue.documento,
      codigoLibro: formValue.codigoLibro,
      fechaPrestamo: formValue.fechaPrestamo,
      fechaDevolucion: formValue.fechaDevolucion || null
    };
  }

  private handleError(err: any): void {
    if (err.error && err.error.message) {
      this.showError(err.error.message);
    } else if (err.error && typeof err.error === 'string') {
      this.showError(err.error);
    } else if (err.status === 400) {
      const msg = this.extractErrorMessage(err);
      this.showError(msg);
    } else {
      this.showError('Ocurrió un error al procesar la solicitud.');
    }
  }

  private extractErrorMessage(err: any): string {
    if (err.error?.message) return err.error.message;
    if (typeof err.error === 'string') return err.error;
    return 'Error en la solicitud.';
  }

  private showSuccess(message: string): void {
    this.successMessage = message;
    this.errorMessage = '';
  }

  private showError(message: string): void {
    this.errorMessage = message;
    this.successMessage = '';
  }

  private clearMessages(): void {
    this.successMessage = '';
    this.errorMessage = '';
  }
}
