import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { LibrosService, Libro } from '../../services/libros.service';

@Component({
  selector: 'app-libros',
  templateUrl: './libros.component.html',
  styleUrls: ['./libros.component.css']
})
export class LibrosComponent implements OnInit {
  libroForm!: FormGroup;
  libros: Libro[] = [];
  selectedLibro: Libro | null = null;
  mensaje: string = '';
  mensajeError: string = '';

  constructor(
    private fb: FormBuilder,
    private librosService: LibrosService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadLibros();
  }

  private initForm(): void {
    this.libroForm = this.fb.group({
      codigo: ['', [Validators.required, Validators.maxLength(6)]],
      titulo: ['', [Validators.required, Validators.maxLength(40)]],
      autor: ['', [Validators.required, Validators.maxLength(80)]]
    });
  }

  loadLibros(): void {
    this.librosService.getAll().subscribe({
      next: (data) => {
        this.libros = data.sort((a, b) => a.codigo.localeCompare(b.codigo));
      },
      error: (err) => {
        this.mensajeError = err.error?.message || 'Error al cargar los libros';
      }
    });
  }

  selectLibro(libro: Libro): void {
    this.selectedLibro = libro;
    this.libroForm.patchValue({
      codigo: libro.codigo,
      titulo: libro.titulo,
      autor: libro.autor
    });
    this.libroForm.get('codigo')?.disable();
    this.clearMessages();
  }

  agregar(): void {
    if (this.libroForm.invalid) {
      this.libroForm.markAllAsTouched();
      return;
    }
    this.clearMessages();
    const libro: Libro = this.libroForm.getRawValue();
    this.librosService.create(libro).subscribe({
      next: () => {
        this.mensaje = 'Libro agregado exitosamente';
        this.loadLibros();
        this.limpiar();
      },
      error: (err) => {
        this.mensajeError = err.error?.message || 'Error al agregar el libro';
      }
    });
  }

  actualizar(): void {
    if (!this.selectedLibro) return;
    if (this.libroForm.invalid) {
      this.libroForm.markAllAsTouched();
      return;
    }
    this.clearMessages();
    const libro: Libro = this.libroForm.getRawValue();
    this.librosService.update(this.selectedLibro.codigo, libro).subscribe({
      next: () => {
        this.mensaje = 'Libro actualizado exitosamente';
        this.loadLibros();
        this.limpiar();
      },
      error: (err) => {
        this.mensajeError = err.error?.message || 'Error al actualizar el libro';
      }
    });
  }

  eliminar(): void {
    if (!this.selectedLibro) return;
    this.clearMessages();
    if (confirm('¿Está seguro de que desea eliminar este libro?')) {
      this.librosService.delete(this.selectedLibro.codigo).subscribe({
        next: () => {
          this.mensaje = 'Libro eliminado exitosamente';
          this.loadLibros();
          this.limpiar();
        },
        error: (err) => {
          this.mensajeError = err.error?.message || 'Error al eliminar el libro';
        }
      });
    }
  }

  limpiar(): void {
    this.libroForm.reset();
    this.libroForm.get('codigo')?.enable();
    this.selectedLibro = null;
    this.clearMessages();
  }

  private clearMessages(): void {
    this.mensaje = '';
    this.mensajeError = '';
  }
}
