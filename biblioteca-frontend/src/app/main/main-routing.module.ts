import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainLayoutComponent } from './main-layout.component';

const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', redirectTo: 'libros', pathMatch: 'full' },
      {
        path: 'libros',
        loadChildren: () => import('./libros/libros.module').then(m => m.LibrosModule)
      },
      {
        path: 'suscriptores',
        loadChildren: () => import('./suscriptores/suscriptores.module').then(m => m.SuscriptoresModule)
      },
      {
        path: 'prestamos',
        loadChildren: () => import('./prestamos/prestamos.module').then(m => m.PrestamosModule)
      },
      {
        path: 'informes',
        loadChildren: () => import('./informes/informes.module').then(m => m.InformesModule)
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class MainRoutingModule {}
