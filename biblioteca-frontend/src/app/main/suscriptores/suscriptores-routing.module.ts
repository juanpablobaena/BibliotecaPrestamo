import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SuscriptoresComponent } from './suscriptores.component';

const routes: Routes = [
  { path: '', component: SuscriptoresComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SuscriptoresRoutingModule {}
