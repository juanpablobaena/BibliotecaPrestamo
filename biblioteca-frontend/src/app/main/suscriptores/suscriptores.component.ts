import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SuscriptoresService, Suscriptor } from '../../services/suscriptores.service';

@Component({
  selector: 'app-suscriptores',
  templateUrl: './suscriptores.component.html',
  styleUrls: ['./suscriptores.component.css']
})
export class SuscriptoresComponent implements OnInit {
  suscriptorForm: FormGroup;
  suscriptores: Suscriptor[] = [];
  isEditing = false;
  selectedDocumento: string | null = null;
  successMessage = '';
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private suscriptoresService: SuscriptoresService
  ) {
    this.suscriptorForm = this.fb.group({
      documento: ['', [Validators.required, Validators.maxLength(15)]],
      nombre: ['', [Validators.required, Validators.maxLength(30)]],
      direccion: ['', [Validators.required, Validators.maxLength(30)]]
    });
  }

  ngOnInit(): void {
    this.listar();
  }

  listar(): void {
    this.suscriptoresService.getAll().subscribe({
      next: (data) => {
        this.suscriptores = data;
      },
      error: (err) => {
        this.showError(err.error?.message || 'Error al cargar suscriptores');
      }
    });
  }

  seleccionar(suscriptor: Suscriptor): void {
    this.isEditing = true;
    this.selectedDocumento = suscriptor.documento;
    this.suscriptorForm.patchValue({
      documento: suscriptor.documento,
      nombre: suscriptor.nombre,
      direccion: suscriptor.direccion
    });
    this.clearMessages();
  }

  agregar(): void {
    if (this.suscriptorForm.invalid) return;

    const suscriptor: Suscriptor = this.suscriptorForm.value;
    this.suscriptoresService.create(suscriptor).subscribe({
      next: () => {
        this.showSuccess('Suscriptor agregado exitosamente');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.showError(err.error?.message || 'Error al agregar suscriptor');
      }
    });
  }

  actualizar(): void {
    if (this.suscriptorForm.invalid || !this.selectedDocumento) return;

    const suscriptor: Suscriptor = this.suscriptorForm.value;
    this.suscriptoresService.update(this.selectedDocumento, suscriptor).subscribe({
      next: () => {
        this.showSuccess('Suscriptor actualizado exitosamente');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.showError(err.error?.message || 'Error al actualizar suscriptor');
      }
    });
  }

  eliminar(): void {
    if (!this.selectedDocumento) return;

    this.suscriptoresService.delete(this.selectedDocumento).subscribe({
      next: () => {
        this.showSuccess('Suscriptor eliminado exitosamente');
        this.listar();
        this.limpiar();
      },
      error: (err) => {
        this.showError(err.error?.message || 'No se puede eliminar: existen préstamos asociados');
      }
    });
  }

  limpiar(): void {
    this.suscriptorForm.reset();
    this.isEditing = false;
    this.selectedDocumento = null;
    this.clearMessages();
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
