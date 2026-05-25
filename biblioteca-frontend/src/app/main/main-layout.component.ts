import { Component } from '@angular/core';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-main-layout',
  template: `
    <div class="main-layout">
      <nav class="sidebar" aria-label="Menú principal">
        <h3>Biblioteca</h3>
        <div class="nav-group">
          <h4>Gestionar</h4>
          <a routerLink="libros" routerLinkActive="active">Libros</a>
          <a routerLink="suscriptores" routerLinkActive="active">Suscriptores</a>
          <a routerLink="prestamos" routerLinkActive="active">Préstamos</a>
        </div>
        <div class="nav-group">
          <h4>Informes</h4>
          <a routerLink="informes" routerLinkActive="active">Préstamos Vigentes</a>
        </div>
        <div class="nav-group">
          <button class="btn-salir" (click)="salir()">Salir</button>
        </div>
      </nav>
      <main class="content">
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .main-layout {
      display: flex;
      min-height: 100vh;
    }
    .sidebar {
      width: 220px;
      background: #2c3e50;
      color: white;
      padding: 1rem;
    }
    .sidebar h3 {
      margin-bottom: 1.5rem;
      text-align: center;
    }
    .nav-group {
      margin-bottom: 1rem;
    }
    .nav-group h4 {
      color: #bdc3c7;
      font-size: 0.85rem;
      text-transform: uppercase;
      margin-bottom: 0.5rem;
    }
    .nav-group a {
      display: block;
      color: #ecf0f1;
      text-decoration: none;
      padding: 0.5rem 0.75rem;
      border-radius: 4px;
      margin-bottom: 0.25rem;
    }
    .nav-group a:hover, .nav-group a.active {
      background: #34495e;
    }
    .btn-salir {
      width: 100%;
      padding: 0.5rem;
      background: #e74c3c;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      margin-top: 1rem;
    }
    .btn-salir:hover {
      background: #c0392b;
    }
    .content {
      flex: 1;
      padding: 2rem;
      background: #f5f6fa;
    }
  `]
})
export class MainLayoutComponent {
  constructor(private authService: AuthService) {}

  salir(): void {
    this.authService.logout();
  }
}
