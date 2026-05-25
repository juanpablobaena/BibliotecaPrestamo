import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { InformePrestamosVigentesComponent } from './informe-prestamos-vigentes.component';

const routes: Routes = [
  { path: '', component: InformePrestamosVigentesComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class InformesRoutingModule {}
