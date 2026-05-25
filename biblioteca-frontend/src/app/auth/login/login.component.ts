import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  errorMessage: string = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loginForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.maxLength(50)]],
      password: ['', [Validators.required, Validators.maxLength(50)]]
    });
  }

  onSubmit(): void {
    this.errorMessage = '';

    const nombre = this.loginForm.get('nombre')?.value?.trim() || '';
    const password = this.loginForm.get('password')?.value?.trim() || '';

    if (!nombre || !password) {
      this.errorMessage = 'Los campos nombre y password son obligatorios';
      return;
    }

    this.authService.login(nombre, password).subscribe({
      next: () => {
        this.router.navigate(['/main']);
      },
      error: (err) => {
        if (err.status === 401) {
          this.errorMessage = 'Credenciales inválidas';
        } else {
          this.errorMessage = 'Error al conectar con el servidor';
        }
      }
    });
  }
}
